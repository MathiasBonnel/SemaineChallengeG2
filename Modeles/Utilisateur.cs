using System.Security.Cryptography;
using System.Text;
using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public abstract class Utilisateur
{
    internal const string Colonnes =
        "u.utilisateur_id, u.utilisateur_login, u.utilisateur_mdp, u.role_id, " +
        "a.atelier_id, a.atelier_nom, " +
        "ca.categorie_id AS atelier_categorie_id, ca.categorie_libelle AS atelier_categorie_libelle";

    internal const string Jointures =
        "LEFT JOIN atelier a ON a.atelier_id = u.atelier_id " +
        "LEFT JOIN categorie ca ON ca.categorie_id = a.categorie_id";

    public int Id { get; set; }
    public string Login { get; set; } = "";
    public string MotDePasseHash { get; set; } = "";
    internal abstract int RoleId { get; }

    protected Utilisateur(int id, string login, string motDePasseHash)
    {
        Id = id;
        Login = login;
        MotDePasseHash = motDePasseHash;
    }

    public static string Hasher(string motDePasse)
    {
        byte[] octets = SHA256.HashData(Encoding.UTF8.GetBytes(motDePasse));
        return Convert.ToHexString(octets);
    }

    public void DefinirMotDePasse(string motDePasse)
    {
        MotDePasseHash = Hasher(motDePasse);
    }

    public bool Authentifier(string motDePasse)
    {
        return string.Equals(Hasher(motDePasse), MotDePasseHash, StringComparison.OrdinalIgnoreCase);
    }

    public abstract bool PeutAcceder(Fonctionnalite f);

    public static Utilisateur? Connecter(string login, string motDePasse)
    {
        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT " + Colonnes + " FROM utilisateur u " + Jointures + " WHERE u.utilisateur_login = @login";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@login", login);

                using (MySqlDataReader reader = cmd.ExecuteReader())
                {
                    if (!reader.Read())
                        return null;

                    Utilisateur utilisateur = DepuisLecteur(reader);
                    return utilisateur.Authentifier(motDePasse) ? utilisateur : null;
                }
            }
        }
    }

    internal static Utilisateur DepuisLecteur(MySqlDataReader r)
    {
        int id = r.Entier("utilisateur_id");
        string login = r.Texte("utilisateur_login");
        string hash = r.Texte("utilisateur_mdp");

        Utilisateur utilisateur = r.Entier("role_id") switch
        {
            1 => new LutinFabricant(id, login, hash),
            2 => new ChefAtelier(id, login, hash),
            3 => new PereNoel(id, login, hash),
            _ => throw new InvalidOperationException("Rôle d'utilisateur inconnu dans la base de données.")
        };

        int? atelierId = r.EntierNullable("atelier_id");
        if (atelierId != null && utilisateur is LutinFabricant lutin)
        {
            Categorie categorie = new Categorie(r.Entier("atelier_categorie_id"), r.Texte("atelier_categorie_libelle"));
            lutin.Atelier = new Atelier(atelierId.Value, r.Texte("atelier_nom"), categorie);
        }

        return utilisateur;
    }

    public override string ToString()
    {
        return Login;
    }
}
