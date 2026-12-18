using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class TableauDeBord
{
    public int LettresRecues { get; set; }
    public int LettresATraiter { get; set; }
    public int JouetsAFabriquer { get; set; }
    public int JouetsAEmballer { get; set; }
    public int JouetsPrets { get; set; }
    public List<Materiau> Materiaux { get; set; } = new List<Materiau>();

    public void Calculer()
    {
        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();

            string sql =
                "SELECT " +
                "(SELECT COUNT(*) FROM lettre WHERE lettre_date_envoi IS NOT NULL) AS lettres_recues, " +
                "(SELECT COUNT(DISTINCT d.lettre_id) FROM demande d JOIN lettre l ON l.lettre_id = d.lettre_id " +
                "   WHERE l.lettre_date_envoi IS NOT NULL AND d.etat_id = @recue) AS lettres_a_traiter, " +
                "(SELECT COUNT(*) FROM demande WHERE etat_id = @valide) AS jouets_a_fabriquer, " +
                "(SELECT COUNT(*) FROM demande WHERE etat_id = @fabrique) AS jouets_a_emballer, " +
                "(SELECT COUNT(*) FROM demande WHERE etat_id = @emballe) AS jouets_prets";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@recue", (int)StatutJouet.LettreRecue);
                cmd.Parameters.AddWithValue("@valide", (int)StatutJouet.ValideParPereNoel);
                cmd.Parameters.AddWithValue("@fabrique", (int)StatutJouet.Fabrique);
                cmd.Parameters.AddWithValue("@emballe", (int)StatutJouet.Emballe);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    reader.Read();
                    LettresRecues = reader.Entier("lettres_recues");
                    LettresATraiter = reader.Entier("lettres_a_traiter");
                    JouetsAFabriquer = reader.Entier("jouets_a_fabriquer");
                    JouetsAEmballer = reader.Entier("jouets_a_emballer");
                    JouetsPrets = reader.Entier("jouets_prets");
                }
            }
        }

        Materiaux = Materiau.ListerTous();
    }
}
