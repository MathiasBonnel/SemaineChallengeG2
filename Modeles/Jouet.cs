using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class Jouet
{

    internal const string Colonnes =
        "j.jouet_id, j.jouet_nom, j.jouet_description, j.jouet_image, " +
        "cj.categorie_id AS jouet_categorie_id, cj.categorie_libelle AS jouet_categorie_libelle, " +
        "t.tranche_id, t.tranche_libelle, t.age_min, t.age_max";

    internal const string Jointures =
        "JOIN categorie cj ON cj.categorie_id = j.categorie_id " +
        "JOIN tranche_age t ON t.tranche_id = j.tranche_id";

    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Description { get; set; } = "";
    public string Image { get; set; } = "";
    public Categorie Categorie { get; set; }
    public TrancheAge TrancheAge { get; set; }
    public List<Composition> Compositions { get; } = new List<Composition>();

    public Jouet(int id, string nom, Categorie categorie, TrancheAge trancheAge)
    {
        Id = id;
        Nom = nom;
        Categorie = categorie;
        TrancheAge = trancheAge;
    }

    internal static Jouet DepuisLecteur(MySqlDataReader r)
    {
        Categorie categorie = new Categorie(r.Entier("jouet_categorie_id"), r.Texte("jouet_categorie_libelle"));
        Jouet jouet = new Jouet(r.Entier("jouet_id"), r.Texte("jouet_nom"), categorie, TrancheAge.DepuisLecteur(r));
        jouet.Description = r.Texte("jouet_description");
        jouet.Image = r.Texte("jouet_image");
        return jouet;
    }
    public static List<Jouet> Lister()
    {
        List<Jouet> jouets = new List<Jouet>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT " + Colonnes + " FROM jouet j " + Jointures + " ORDER BY j.jouet_nom";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                    jouets.Add(DepuisLecteur(reader));
            }
        }

        ChargerCompositions(jouets);
        return jouets;
    }
    public void ChargerCompositions()
    {
        ChargerCompositions(new[] { this });
    }
    internal static void ChargerCompositions(IEnumerable<Jouet> jouets)
    {
        List<Jouet> liste = jouets.ToList();
        if (liste.Count == 0)
            return;

        foreach (Jouet jouet in liste)
            jouet.Compositions.Clear();

        Dictionary<int, List<Jouet>> parId = liste
            .GroupBy(j => j.Id)
            .ToDictionary(g => g.Key, g => g.ToList());

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT co.jouet_id AS composer_jouet_id, co.quantite, " + Materiau.Colonnes +
                         " FROM composer co JOIN materiel m ON m.materiel_id = co.materiel_id";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (!parId.TryGetValue(reader.Entier("composer_jouet_id"), out List<Jouet>? cibles))
                        continue;

                    foreach (Jouet cible in cibles)
                        cible.Compositions.Add(new Composition(Materiau.DepuisLecteur(reader), reader.Entier("quantite")));
                }
            }
        }
    }
    public bool EstFabricable()
    {
        if (Compositions.Count == 0)
            return false;

        return Compositions.All(c => c.Materiau.QuantiteStock >= c.QuantiteRequise);
    }

    public override string ToString()
    {
        return Nom;
    }
}
