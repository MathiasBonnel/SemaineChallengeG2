using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class Fabrication
{
    public LigneLettre Ligne { get; }
    public LutinFabricant? Lutin { get; internal set; }
    public DateTime DateMaj { get; }

    public int Id => Ligne.Id;
    public StatutJouet Statut => Ligne.Statut;

    public Fabrication(LigneLettre ligne, LutinFabricant? lutin, DateTime dateMaj)
    {
        Ligne = ligne;
        Lutin = lutin;
        DateMaj = dateMaj;
    }

    public static List<Fabrication> Lister(StatutJouet[] statuts, LutinFabricant? lutin = null)
    {
        List<Fabrication> fabrications = new List<Fabrication>();
        string etats = string.Join(",", statuts.Select(s => (int)s));

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT " + LigneLettre.Colonnes + ", " + Jouet.Colonnes + ", " + Utilisateur.Colonnes +
                         " FROM demande d JOIN jouet j ON j.jouet_id = d.jouet_id " + Jouet.Jointures +
                         " LEFT JOIN utilisateur u ON u.utilisateur_id = d.utilisateur_id " + Utilisateur.Jointures +
                         " WHERE d.etat_id IN (" + etats + ")";

            if (lutin != null)
                sql += " AND d.utilisateur_id = @lutin";

            sql += " ORDER BY d.date_maj, d.demande_id";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                if (lutin != null)
                    cmd.Parameters.AddWithValue("@lutin", lutin.Id);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        LutinFabricant? affecte = null;
                        if (reader.EntierNullable("utilisateur_id") != null)
                            affecte = Utilisateur.DepuisLecteur(reader) as LutinFabricant;

                        fabrications.Add(new Fabrication(LigneLettre.DepuisLecteur(reader), affecte, reader.Date("date_maj")));
                    }
                }
            }
        }

        return fabrications;
    }
    public void AvancerStatut()
    {
        StatutJouet suivant;

        switch (Statut)
        {
            case StatutJouet.EnFabrication:
                suivant = StatutJouet.Fabrique;
                break;
            case StatutJouet.Fabrique:
                suivant = StatutJouet.Emballe;
                break;
            default:
                throw new InvalidOperationException("Le statut de cette fabrication ne peut pas avancer.");
        }

        Ligne.ChangerEtat(suivant);
    }
}
