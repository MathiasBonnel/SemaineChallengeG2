using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class Materiau
{
    internal const string Colonnes = "m.materiel_id, m.materiel_nom, m.materiel_stock, m.materiel_unite, m.materiel_seuil_min";

    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Unite { get; set; } = "";
    public int QuantiteStock { get; private set; }
    public int SeuilMinimal { get; set; }

    public Materiau(int id, string nom, string unite, int quantiteStock, int seuilMinimal)
    {
        Id = id;
        Nom = nom;
        Unite = unite;
        QuantiteStock = quantiteStock;
        SeuilMinimal = seuilMinimal;
    }

    internal static Materiau DepuisLecteur(MySqlDataReader r)
    {
        return new Materiau(r.Entier("materiel_id"), r.Texte("materiel_nom"), r.Texte("materiel_unite"),
                            r.Entier("materiel_stock"), r.Entier("materiel_seuil_min"));
    }
    public static List<Materiau> ListerTous()
    {
        List<Materiau> materiaux = new List<Materiau>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT " + Colonnes + " FROM materiel m ORDER BY m.materiel_nom";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    materiaux.Add(DepuisLecteur(reader));
            }
        }

        return materiaux;
    }
    public bool EstSousSeuil()
    {
        return QuantiteStock < SeuilMinimal;
    }
    public void Retirer(int quantite)
    {
        if (quantite <= 0)
            throw new ArgumentException("La quantité à retirer doit être positive.", nameof(quantite));

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            RetirerEnBase(quantite, cnx, null);
        }

        AppliquerRetraitLocal(quantite);
    }
    public void Reapprovisionner(int quantite)
    {
        if (quantite <= 0)
            throw new ArgumentException("La quantité reçue doit être positive.", nameof(quantite));

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "UPDATE materiel SET materiel_stock = materiel_stock + @quantite WHERE materiel_id = @id";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@quantite", quantite);
                cmd.Parameters.AddWithValue("@id", Id);
                cmd.ExecuteNonQuery();
            }
        }

        QuantiteStock += quantite;
    }

    internal void RetirerEnBase(int quantite, MySqlConnection cnx, MySqlTransaction? transaction)
    {
        string sql = "UPDATE materiel SET materiel_stock = materiel_stock - @quantite " +
                     "WHERE materiel_id = @id AND materiel_stock >= @quantite";

        using (MySqlCommand cmd = new MySqlCommand(sql, cnx, transaction))
        {
            cmd.Parameters.AddWithValue("@quantite", quantite);
            cmd.Parameters.AddWithValue("@id", Id);

            if (cmd.ExecuteNonQuery() != 1)
                throw new InvalidOperationException($"Stock insuffisant pour {Nom}.");
        }
    }
    internal void AppliquerRetraitLocal(int quantite)
    {
        QuantiteStock -= quantite;
    }

    public override string ToString()
    {
        return Nom;
    }
}
