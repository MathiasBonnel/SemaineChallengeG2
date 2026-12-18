using MySql.Data.MySqlClient;

namespace AtelierLutins.Modeles;

public class ChefAtelier : LutinFabricant
{
    internal override int RoleId => 2;

    public ChefAtelier(int id, string login, string motDePasseHash)
        : base(id, login, motDePasseHash)
    {
    }

    public override bool PeutAcceder(Fonctionnalite f)
    {
        return base.PeutAcceder(f)
            || f == Fonctionnalite.Stocks
            || f == Fonctionnalite.LancementFabrication;
    }
    public List<Materiau> ConsulterStocks()
    {
        return Materiau.ListerTous();
    }
    public void ModifierStock(Materiau m, int quantite)
    {
        m.Reapprovisionner(quantite);
    }
    public List<LigneLettre> ListerJouetsAFabriquer()
    {
        return LigneLettre.ListerParStatut(StatutJouet.ValideParPereNoel);
    }
    public List<Fabrication> ListerFabrications()
    {
        StatutJouet[] statuts = { StatutJouet.EnFabrication, StatutJouet.Fabrique };
        return Fabrication.Lister(statuts);
    }
    public List<LutinFabricant> ListerLutins()
    {
        return LutinFabricant.ListerTous();
    }
    public Fabrication LancerFabrication(LigneLettre l)
    {
        if (l.Statut != StatutJouet.ValideParPereNoel)
            throw new InvalidOperationException("Seul un jouet validé par le Père Noël peut être lancé en fabrication.");
        l.Jouet.ChargerCompositions();
        if (!l.Jouet.EstFabricable())
            throw new InvalidOperationException($"Stock de matériaux insuffisant pour fabriquer « {l.Jouet.Nom} ».");

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();

            using (MySqlTransaction transaction = cnx.BeginTransaction())
            {
                try
                {
                    foreach (Composition c in l.Jouet.Compositions)
                        c.Materiau.RetirerEnBase(c.QuantiteRequise, cnx, transaction);

                    string sql = "UPDATE demande SET etat_id = @nouveau WHERE demande_id = @id AND etat_id = @ancien";
                    using (MySqlCommand cmd = new MySqlCommand(sql, cnx, transaction))
                    {
                        cmd.Parameters.AddWithValue("@nouveau", (int)StatutJouet.EnFabrication);
                        cmd.Parameters.AddWithValue("@id", l.Id);
                        cmd.Parameters.AddWithValue("@ancien", (int)StatutJouet.ValideParPereNoel);

                        if (cmd.ExecuteNonQuery() != 1)
                            throw new InvalidOperationException("Ce jouet n'est plus en attente de fabrication. Actualisez la liste.");
                    }

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        foreach (Composition c in l.Jouet.Compositions)
            c.Materiau.AppliquerRetraitLocal(c.QuantiteRequise);

        l.Statut = StatutJouet.EnFabrication;
        return new Fabrication(l, null, DateTime.Now);
    }

    public void AffecterLutin(Fabrication f, LutinFabricant lutin)
    {
        if (lutin.Atelier == null)
            throw new InvalidOperationException("Ce lutin n'appartient à aucun atelier.");

        if (!lutin.Atelier.PeutTraiter(f.Ligne.Jouet))
            throw new InvalidOperationException($"L'atelier « {lutin.Atelier.Nom} » ne traite pas ce type de jouet.");

        using (MySqlConnection cnx = ConnexionSql.Creer())
        {
            cnx.Open();
            string sql = "UPDATE demande SET utilisateur_id = @lutin WHERE demande_id = @id AND etat_id IN (@enFabrication, @fabrique)";

            using (MySqlCommand cmd = new MySqlCommand(sql, cnx))
            {
                cmd.Parameters.AddWithValue("@lutin", lutin.Id);
                cmd.Parameters.AddWithValue("@id", f.Id);
                cmd.Parameters.AddWithValue("@enFabrication", (int)StatutJouet.EnFabrication);
                cmd.Parameters.AddWithValue("@fabrique", (int)StatutJouet.Fabrique);

                if (cmd.ExecuteNonQuery() != 1)
                    throw new InvalidOperationException("Cette fabrication ne peut plus être affectée. Actualisez la liste.");
            }
        }

        f.Lutin = lutin;
    }
}
