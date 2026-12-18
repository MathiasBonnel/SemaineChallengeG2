using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;
public class Categorie
{
    public int Id { get; set; }
    public string Libelle { get; set; } = "";

    public Categorie(int id, string libelle)
    {
        Id = id;
        Libelle = libelle;
    }
    public static List<Categorie> ListerToutes()
    {
        List<Categorie> categories = new List<Categorie>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT categorie_id, categorie_libelle FROM categorie ORDER BY categorie_libelle";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    categories.Add(new Categorie(reader.Entier("categorie_id"), reader.Texte("categorie_libelle")));
            }
        }

        return categories;
    }

    public override string ToString()
    {
        return Libelle;
    }
}
