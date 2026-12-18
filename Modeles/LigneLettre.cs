using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class LigneLettre
{
    internal const string Colonnes = "d.demande_id, d.demande_rang, d.etat_id, d.date_maj, d.lettre_id";

    public int Id { get; set; }
    public int Rang { get; set; }
    public Jouet Jouet { get; set; }
    public StatutJouet Statut { get; internal set; } = StatutJouet.LettreRecue;

    public LigneLettre(int id, int rang, Jouet jouet)
    {
        Id = id;
        Rang = rang;
        Jouet = jouet;
    }

    internal static LigneLettre DepuisLecteur(MySqlDataReader r)
    {
        LigneLettre ligne = new LigneLettre(r.Entier("demande_id"), r.Entier("demande_rang"), Jouet.DepuisLecteur(r));
        ligne.Statut = (StatutJouet)r.Entier("etat_id");
        return ligne;
    }

    public static List<LigneLettre> ListerParStatut(StatutJouet statut)
    {
        List<LigneLettre> lignes = new List<LigneLettre>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT " + Colonnes + ", " + Jouet.Colonnes +
                         " FROM demande d JOIN jouet j ON j.jouet_id = d.jouet_id " + Jouet.Jointures +
                         " WHERE d.etat_id = @etat ORDER BY d.date_maj, d.demande_id";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@etat", (int)statut);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                        lignes.Add(DepuisLecteur(reader));
                }
            }
        }

        Jouet.ChargerCompositions(lignes.Select(l => l.Jouet));
        return lignes;
    }

    public void Valider()
    {
        if (Statut != StatutJouet.LettreRecue)
            throw new InvalidOperationException("Ce jouet a déjà été traité par le Père Noël.");

        ChangerEtat(StatutJouet.ValideParPereNoel);
    }

    public void Refuser()
    {
        if (Statut != StatutJouet.LettreRecue)
            throw new InvalidOperationException("Ce jouet a déjà été traité par le Père Noël.");

        ChangerEtat(StatutJouet.RefuseParPereNoel);
    }

    internal void ChangerEtat(StatutJouet nouveau)
    {
        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "UPDATE demande SET etat_id = @nouveau WHERE demande_id = @id AND etat_id = @ancien";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@nouveau", (int)nouveau);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.Parameters.AddWithValue("@ancien", (int)Statut);

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Ce jouet vient d'être modifié par quelqu'un d'autre. Actualisez la liste.");
            }
        }

        Statut = nouveau;
    }
}
