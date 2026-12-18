using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class TrancheAge
{
    public int Id { get; set; }
    public string Libelle { get; set; } = "";
    public int AgeMin { get; set; }
    public int AgeMax { get; set; }

    public TrancheAge(int id, string libelle, int ageMin, int ageMax)
    {
        Id = id;
        Libelle = libelle;
        AgeMin = ageMin;
        AgeMax = ageMax;
    }

    internal static TrancheAge DepuisLecteur(MySqlDataReader r)
    {
        return new TrancheAge(r.Entier("tranche_id"), r.Texte("tranche_libelle"), r.Entier("age_min"), r.Entier("age_max"));
    }

    public static List<TrancheAge> ListerToutes()
    {
        List<TrancheAge> tranches = new List<TrancheAge>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT tranche_id, tranche_libelle, age_min, age_max FROM tranche_age ORDER BY age_min, age_max";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    tranches.Add(DepuisLecteur(reader));
            }
        }

        return tranches;
    }

    public override string ToString()
    {
        return Libelle;
    }
}
