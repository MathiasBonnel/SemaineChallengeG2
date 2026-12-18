using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;
public class Atelier
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public Categorie Categorie { get; set; }

    public Atelier(int id, string nom, Categorie categorie)
    {
        Id = id;
        Nom = nom;
        Categorie = categorie;
    }
    public static List<Atelier> ListerTous()
    {
        List<Atelier> ateliers = new List<Atelier>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT a.atelier_id, a.atelier_nom, c.categorie_id, c.categorie_libelle " +
                         "FROM atelier a JOIN categorie c ON c.categorie_id = a.categorie_id " +
                         "ORDER BY a.atelier_nom";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    Categorie categorie = new Categorie(reader.Entier("categorie_id"), reader.Texte("categorie_libelle"));
                    ateliers.Add(new Atelier(reader.Entier("atelier_id"), reader.Texte("atelier_nom"), categorie));
                }
            }
        }

        return ateliers;
    }
    public bool PeutTraiter(Jouet jouet)
    {
        return jouet.Categorie.Id == Categorie.Id;
    }

    public override string ToString()
    {
        return Nom;
    }
}
