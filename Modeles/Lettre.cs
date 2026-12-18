using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class Lettre
{
    public int Id { get; set; }
    public int Annee { get; set; }
    public string Message { get; set; } = "";
    public DateTime DateEnvoi { get; set; }
    public List<LigneLettre> Lignes { get; } = new List<LigneLettre>();

    public Lettre(int id, int annee, string message, DateTime dateEnvoi)
    {
        Id = id;
        Annee = annee;
        Message = message;
        DateEnvoi = dateEnvoi;
    }

    public static List<Lettre> ListerATraiter()
    {
        List<Lettre> resultat = new List<Lettre>();
        Dictionary<int, Lettre> parId = new Dictionary<int, Lettre>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT l.lettre_id, l.lettre_annee, l.lettre_message, l.lettre_date_envoi, " +
                         LigneLettre.Colonnes + ", " + Jouet.Colonnes +
                         " FROM lettre l" +
                         " JOIN demande d ON d.lettre_id = l.lettre_id" +
                         " JOIN jouet j ON j.jouet_id = d.jouet_id " + Jouet.Jointures +
                         " WHERE l.lettre_date_envoi IS NOT NULL" +
                         " AND EXISTS (SELECT 1 FROM demande x WHERE x.lettre_id = l.lettre_id AND x.etat_id = @attente)" +
                         " ORDER BY l.lettre_date_envoi, l.lettre_id, d.demande_rang";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@attente", (int)StatutJouet.LettreRecue);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int id = reader.Entier("lettre_id");

                        if (!parId.TryGetValue(id, out Lettre? lettre))
                        {
                            lettre = new Lettre(id, reader.Entier("lettre_annee"), reader.Texte("lettre_message"), reader.Date("lettre_date_envoi"));
                            parId[id] = lettre;
                            resultat.Add(lettre);
                        }

                        lettre.Lignes.Add(LigneLettre.DepuisLecteur(reader));
                    }
                }
            }
        }

        return resultat;
    }

    public bool EstTraitee()
    {
        return Lignes.All(l => l.Statut != StatutJouet.LettreRecue);
    }
}
