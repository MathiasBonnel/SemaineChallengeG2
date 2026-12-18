using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class LutinFabricant : Utilisateur
{
    public Atelier? Atelier { get; set; }

    internal override int RoleId => 1;

    public LutinFabricant(int id, string login, string motDePasseHash)
        : base(id, login, motDePasseHash)
    {
    }

    public override bool PeutAcceder(Fonctionnalite f)
    {
        return f == Fonctionnalite.Fabrications || f == Fonctionnalite.TableauDeBord;
    }
    public static List<LutinFabricant> ListerTous()
    {
        List<LutinFabricant> lutins = new List<LutinFabricant>();

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "SELECT " + Colonnes + " FROM utilisateur u " + Jointures +
                         " WHERE u.role_id IN (1, 2) ORDER BY u.utilisateur_login";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            using (MySqlDataReader reader = cmd.ExecuteReader())
            {
                while (reader.Read())
                {
                    if (DepuisLecteur(reader) is LutinFabricant lutin)
                        lutins.Add(lutin);
                }
            }
        }

        return lutins;
    }

    public List<Fabrication> ConsulterFabrications()
    {
        StatutJouet[] statuts = { StatutJouet.EnFabrication, StatutJouet.Fabrique, StatutJouet.Emballe };
        return Fabrication.Lister(statuts, this);
    }

    public void ChangerStatut(Fabrication f, StatutJouet s)
    {
        if (f.Lutin == null || f.Lutin.Id != Id)
            throw new InvalidOperationException("Cette fabrication n'est pas confiée à ce lutin.");

        bool statutSuivant =
            (f.Statut == StatutJouet.EnFabrication && s == StatutJouet.Fabrique) ||
            (f.Statut == StatutJouet.Fabrique && s == StatutJouet.Emballe);

        if (!statutSuivant)
            throw new InvalidOperationException($"Passage de « {f.Statut.Libelle()} » à « {s.Libelle()} » impossible.");

        f.AvancerStatut();
    }
}
