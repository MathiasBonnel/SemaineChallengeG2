using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class PereNoel : ChefAtelier
{
    internal override int RoleId => 3;

    public PereNoel(int id, string login, string motDePasseHash)
        : base(id, login, motDePasseHash)
    {
    }

    public override bool PeutAcceder(Fonctionnalite f)
    {
        return base.PeutAcceder(f)
            || f == Fonctionnalite.TraitementLettres
            || f == Fonctionnalite.Catalogue
            || f == Fonctionnalite.ComptesLutins;
    }

    public List<Lettre> ListerLettresATraiter()
    {
        return Lettre.ListerATraiter();
    }

    public void ValiderJouet(LigneLettre l)
    {
        l.Valider();
    }

    public void RefuserJouet(LigneLettre l)
    {
        l.Refuser();
    }

    public void ValiderTousLesJouets(Lettre l)
    {
        DecisionPourTous(l, StatutJouet.ValideParPereNoel);
    }

    public void RefuserTousLesJouets(Lettre l)
    {
        DecisionPourTous(l, StatutJouet.RefuseParPereNoel);
    }

    private static void DecisionPourTous(Lettre l, StatutJouet decision)
    {
        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "UPDATE demande SET etat_id = @decision WHERE lettre_id = @lettre AND etat_id = @attente";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@decision", (int)decision);
                cmd.Parameters.AddWithValue("@lettre", l.Id);
                cmd.Parameters.AddWithValue("@attente", (int)StatutJouet.LettreRecue);
                cmd.ExecuteNonQuery();
            }
        }

        foreach (LigneLettre ligne in l.Lignes.Where(x => x.Statut == StatutJouet.LettreRecue))
            ligne.Statut = decision;
    }

    public void AjouterJouet(Jouet j)
    {
        VerifierJouet(j);

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();

            using (MySqlTransaction transaction = cnx.BeginTransaction())
            {
                try
                {
                    string sql = "INSERT INTO jouet (jouet_nom, jouet_description, jouet_image, categorie_id, tranche_id) " +
                                 "VALUES (@nom, @description, @image, @categorie, @tranche)";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cnx, transaction))
                    {
                        RemplirParametres(cmd, j);
                        cmd.ExecuteNonQuery();
                        j.Id = (int)cmd.LastInsertedId;
                    }

                    InsererCompositions(cnx, transaction, j);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public void ModifierJouet(Jouet j)
    {
        VerifierJouet(j);

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();

            using (MySqlTransaction transaction = cnx.BeginTransaction())
            {
                try
                {
                    string sql = "UPDATE jouet SET jouet_nom = @nom, jouet_description = @description, jouet_image = @image, " +
                                 "categorie_id = @categorie, tranche_id = @tranche WHERE jouet_id = @id";

                    using (MySqlCommand cmd = new MySqlCommand(sql, cnx, transaction))
                    {
                        RemplirParametres(cmd, j);
                        cmd.Parameters.AddWithValue("@id", j.Id);
                        cmd.ExecuteNonQuery();
                    }

                    using (MySqlCommand cmd = new MySqlCommand("DELETE FROM composer WHERE jouet_id = @id", cnx, transaction))
                    {
                        cmd.Parameters.AddWithValue("@id", j.Id);
                        cmd.ExecuteNonQuery();
                    }

                    InsererCompositions(cnx, transaction, j);
                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public void SupprimerJouet(Jouet j)
    {
        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();

            using (MySqlCommand cmd = new MySqlCommand("DELETE FROM jouet WHERE jouet_id = @id", cnx))
            {
                cmd.Parameters.AddWithValue("@id", j.Id);

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (MySqlException ex) when (ex.Number == 1451)
                {
                    throw new InvalidOperationException($"« {j.Nom} » est demandé dans une lettre : suppression impossible.", ex);
                }
            }
        }
    }

    private static void VerifierJouet(Jouet j)
    {
        if (string.IsNullOrWhiteSpace(j.Nom))
            throw new InvalidOperationException("Le jouet doit avoir un nom.");

        if (j.Compositions.Count == 0)
            throw new InvalidOperationException("Un jouet doit nécessiter au moins un matériau.");

        if (j.Compositions.Any(c => c.QuantiteRequise <= 0))
            throw new InvalidOperationException("Chaque quantité de matériau doit être positive.");
    }

    private static void RemplirParametres(MySqlCommand cmd, Jouet j)
    {
        cmd.Parameters.AddWithValue("@nom", j.Nom);
        cmd.Parameters.AddWithValue("@description", string.IsNullOrWhiteSpace(j.Description) ? DBNull.Value : j.Description);
        cmd.Parameters.AddWithValue("@image", string.IsNullOrWhiteSpace(j.Image) ? DBNull.Value : j.Image);
        cmd.Parameters.AddWithValue("@categorie", j.Categorie.Id);
        cmd.Parameters.AddWithValue("@tranche", j.TrancheAge.Id);
    }

    private static void InsererCompositions(MySqlConnection cnx, MySqlTransaction transaction, Jouet j)
    {
        foreach (Composition c in j.Compositions)
        {
            string sql = "INSERT INTO composer (jouet_id, materiel_id, quantite) VALUES (@jouet, @materiel, @quantite)";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx, transaction))
            {
                cmd.Parameters.AddWithValue("@jouet", j.Id);
                cmd.Parameters.AddWithValue("@materiel", c.Materiau.Id);
                cmd.Parameters.AddWithValue("@quantite", c.QuantiteRequise);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public void CreerCompteLutin(LutinFabricant l)
    {
        VerifierCompte(l);

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "INSERT INTO utilisateur (utilisateur_login, utilisateur_mdp, role_id, atelier_id) " +
                         "VALUES (@login, @mdp, @role, @atelier)";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                RemplirParametresCompte(cmd, l);

                try
                {
                    cmd.ExecuteNonQuery();
                    l.Id = (int)cmd.LastInsertedId;
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException($"L'identifiant « {l.Login} » est déjà utilisé.", ex);
                }
            }
        }
    }

    public void ModifierCompteLutin(LutinFabricant l)
    {
        VerifierCompte(l);

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "UPDATE utilisateur SET utilisateur_login = @login, utilisateur_mdp = @mdp, " +
                         "role_id = @role, atelier_id = @atelier WHERE utilisateur_id = @id";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                RemplirParametresCompte(cmd, l);
                cmd.Parameters.AddWithValue("@id", l.Id);

                try
                {
                    cmd.ExecuteNonQuery();
                }
                catch (MySqlException ex) when (ex.Number == 1062)
                {
                    throw new InvalidOperationException($"L'identifiant « {l.Login} » est déjà utilisé.", ex);
                }
            }
        }
    }

    public void SupprimerCompteLutin(LutinFabricant l)
    {
        if (l.Id == Id)
            throw new InvalidOperationException("Vous ne pouvez pas supprimer votre propre compte.");

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();

            using (MySqlCommand cmd = new MySqlCommand("DELETE FROM utilisateur WHERE utilisateur_id = @id", cnx))
            {
                cmd.Parameters.AddWithValue("@id", l.Id);
                cmd.ExecuteNonQuery();
            }
        }
    }

    private static void VerifierCompte(LutinFabricant l)
    {
        if (l is PereNoel)
            throw new InvalidOperationException("Le compte du Père Noël ne se gère pas ici.");

        if (string.IsNullOrWhiteSpace(l.Login))
            throw new InvalidOperationException("Le compte doit avoir un identifiant.");

        if (string.IsNullOrEmpty(l.MotDePasseHash))
            throw new InvalidOperationException("Le compte doit avoir un mot de passe (voir DefinirMotDePasse).");

        if (l.Atelier == null)
            throw new InvalidOperationException("Un lutin doit appartenir à un atelier.");
    }

    private static void RemplirParametresCompte(MySqlCommand cmd, LutinFabricant l)
    {
        cmd.Parameters.AddWithValue("@login", l.Login);
        cmd.Parameters.AddWithValue("@mdp", l.MotDePasseHash);
        cmd.Parameters.AddWithValue("@role", l.RoleId);
        cmd.Parameters.AddWithValue("@atelier", l.Atelier!.Id);
    }
}
