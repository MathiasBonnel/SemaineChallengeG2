using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;
internal class VueComptes : VueBase
{
    private const string RoleLutin = "Lutin fabricant";
    private const string RoleChef = "Chef d'atelier";

    private readonly PereNoel _pere;
    private readonly DataGridView _grille = Theme.CreerGrille();
    private readonly TextBox _login = Theme.ChampTexte();
    private readonly TextBox _motDePasse = Theme.ChampTexte();
    private readonly ComboBox _role = Theme.Liste();
    private readonly ComboBox _atelier = Theme.Liste();
    private readonly Label _aide = Theme.Etiquette("");
    private readonly Button _boutonSupprimer = Theme.Bouton("Supprimer", danger: true);

    private LutinFabricant? _courant;  

    public VueComptes(PereNoel pere)
    {
        _pere = pere;
        _boutonSupprimer.Enabled = false;

        TableLayoutPanel racine = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        TableLayoutPanel corps = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        corps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        corps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));

        Theme.AjouterColonne(_grille, "Identifiant", 30);
        Theme.AjouterColonne(_grille, "Rôle", 25);
        Theme.AjouterColonne(_grille, "Atelier", 45);
        _grille.Margin = new Padding(0, 0, 16, 0);
        _grille.SelectionChanged += (s, e) => ChargerSelection();

        corps.Controls.Add(_grille, 0, 0);
        corps.Controls.Add(CreerFormulaire(), 1, 0);

        racine.Controls.Add(EnTete("Comptes des lutins", BoutonActualiser()), 0, 0);
        racine.Controls.Add(corps, 0, 1);
        Controls.Add(racine);
    }

    private Control CreerFormulaire()
    {
        TableLayoutPanel f = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 6,
            Margin = new Padding(0)
        };
        f.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        _motDePasse.UseSystemPasswordChar = true;
        _role.Items.Add(RoleLutin);
        _role.Items.Add(RoleChef);
        _role.SelectedIndex = 0;

        Label titre = Theme.SousTitre("Compte sélectionné");
        f.Controls.Add(titre, 0, 0);
        f.SetColumnSpan(titre, 2);

        f.Controls.Add(Theme.Etiquette("Identifiant"), 0, 1);
        f.Controls.Add(_login, 1, 1);
        f.Controls.Add(Theme.Etiquette("Mot de passe"), 0, 2);
        f.Controls.Add(_motDePasse, 1, 2);
        f.Controls.Add(_aide, 1, 3);
        f.Controls.Add(Theme.Etiquette("Rôle"), 0, 4);
        f.Controls.Add(_role, 1, 4);

        Label etiquetteAtelier = Theme.Etiquette("Atelier");
        f.RowCount = 7;
        f.Controls.Add(etiquetteAtelier, 0, 5);
        f.Controls.Add(_atelier, 1, 5);

        Button enregistrer = Theme.Bouton("Enregistrer");
        enregistrer.Click += (s, e) => Enregistrer();

        Button nouveau = Theme.Bouton("Nouveau compte", principal: false);
        nouveau.Click += (s, e) => NouveauCompte();

        _boutonSupprimer.Click += (s, e) => Supprimer();

        FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(0, 12, 0, 0) };
        actions.Controls.Add(enregistrer);
        actions.Controls.Add(nouveau);
        actions.Controls.Add(_boutonSupprimer);
        f.Controls.Add(actions, 1, 6);

        return f;
    }

    public override void Actualiser()
    {
        int? idCourant = _courant?.Id;

        _atelier.DataSource = Atelier.ListerTous();
        _atelier.DisplayMember = "Nom";

        _grille.Rows.Clear();

        foreach (LutinFabricant compte in _pere.ListerLutins())
        {
            int index = _grille.Rows.Add(compte.Login, compte is ChefAtelier ? RoleChef : RoleLutin,
                                         compte.Atelier == null ? "—" : compte.Atelier.Nom);
            _grille.Rows[index].Tag = compte;
        }

        if (idCourant != null)
            Theme.Selectionner(_grille, tag => tag is LutinFabricant l && l.Id == idCourant);

        ChargerSelection();
    }

    private void ChargerSelection()
    {
        LutinFabricant? compte = Theme.Choix(_grille) as LutinFabricant;

        if (compte == null)
            return;

        _courant = compte;
        _login.Text = compte.Login;
        _motDePasse.Clear();
        _aide.Text = "Laissez vide pour garder le mot de passe actuel.";
        _role.SelectedIndex = compte is ChefAtelier ? 1 : 0;

        for (int i = 0; i < _atelier.Items.Count; i++)
        {
            if (_atelier.Items[i] is Atelier a && compte.Atelier != null && a.Id == compte.Atelier.Id)
                _atelier.SelectedIndex = i;
        }

        _boutonSupprimer.Enabled = true;
    }

    private void NouveauCompte()
    {
        _courant = null;
        _grille.ClearSelection();
        _login.Clear();
        _motDePasse.Clear();
        _aide.Text = "Obligatoire pour un nouveau compte.";
        _role.SelectedIndex = 0;

        if (_atelier.Items.Count > 0)
            _atelier.SelectedIndex = 0;

        _boutonSupprimer.Enabled = false;
        _login.Focus();
    }

    private void Enregistrer()
    {
        Atelier? atelier = _atelier.SelectedItem as Atelier;
        string login = _login.Text.Trim();
        string motDePasse = _motDePasse.Text;

        if (atelier == null)
        {
            Messages.Avertir("Choisissez l'atelier du lutin.");
            return;
        }

        if (_courant == null && motDePasse.Length == 0)
        {
            Messages.Avertir("Saisissez un mot de passe pour ce nouveau compte.");
            return;
        }

        string hash = motDePasse.Length > 0 ? Utilisateur.Hasher(motDePasse) : _courant!.MotDePasseHash;
        int id = _courant == null ? 0 : _courant.Id;

        LutinFabricant compte;
        if (_role.SelectedIndex == 1)
            compte = new ChefAtelier(id, login, hash);
        else
            compte = new LutinFabricant(id, login, hash);

        compte.Atelier = atelier;

        bool reussi = Securiser(() =>
        {
            if (_courant == null)
                _pere.CreerCompteLutin(compte);
            else
                _pere.ModifierCompteLutin(compte);
        });

        if (!reussi)
            return;

        _courant = compte;
        ActualiserEnSecurite();
        int idCompte = compte.Id;
        Theme.Selectionner(_grille, tag => tag is LutinFabricant l && l.Id == idCompte);
        Messages.Info("Le compte « " + login + " » a été enregistré.");
    }

    private void Supprimer()
    {
        if (_courant == null)
            return;

        LutinFabricant aSupprimer = _courant;

        if (!Messages.Confirmer("Supprimer le compte « " + aSupprimer.Login + " » ?\n" +
                                "Les fabrications qui lui étaient confiées n'auront plus de lutin."))
            return;

        if (Securiser(() => _pere.SupprimerCompteLutin(aSupprimer)))
        {
            _courant = null;
            ActualiserEnSecurite();
            NouveauCompte();
        }
    }
}
