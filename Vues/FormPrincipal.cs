using AtelierLutins.Modeles;
using MySql.Data.MySqlClient;

namespace AtelierLutins.Vues;

internal class FormPrincipal : Form
{
    private sealed class EntreeMenu
    {
        public string Texte { get; }
        public Fonctionnalite Droit { get; }
        public Func<VueBase> Creer { get; }

        public EntreeMenu(string texte, Fonctionnalite droit, Func<VueBase> creer)
        {
            Texte = texte;
            Droit = droit;
            Creer = creer;
        }
    }

    private readonly Utilisateur _utilisateur;
    private readonly Panel _contenu = new Panel();
    private readonly List<Button> _boutonsMenu = new List<Button>();
    public bool Deconnexion { get; private set; }

    public FormPrincipal(Utilisateur utilisateur)
    {
        _utilisateur = utilisateur;

        Text = "Atelier du Père Noël";
        Size = new Size(1280, 780);
        MinimumSize = new Size(1100, 680);
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Fond;
        Font = Theme.Police;

        TableLayoutPanel racine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Margin = new Padding(0),
            Padding = new Padding(0)
        };
        racine.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250));
        racine.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        racine.RowStyles.Add(new RowStyle(SizeType.Absolute, 64));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Control entete = CreerEntete();
        racine.Controls.Add(entete, 0, 0);
        racine.SetColumnSpan(entete, 2);

        racine.Controls.Add(CreerMenu(), 0, 1);

        _contenu.Dock = DockStyle.Fill;
        _contenu.BackColor = Theme.Fond;
        _contenu.Margin = new Padding(0);
        racine.Controls.Add(_contenu, 1, 1);

        Controls.Add(racine);

        // Affiche le premier écran autorisé à l'ouverture de la fenêtre.
        Shown += (s, e) =>
        {
            if (_boutonsMenu.Count > 0)
                _boutonsMenu[0].PerformClick();
        };
    }

    private Control CreerEntete()
    {
        TableLayoutPanel entete = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Sapin,
            ColumnCount = 3,
            RowCount = 1,
            Margin = new Padding(0),
            Padding = new Padding(20, 0, 16, 0)
        };
        entete.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        entete.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        entete.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        Label titre = new Label
        {
            Text = "Atelier du Père Noël",
            Font = new Font("Segoe UI Semibold", 16f),
            ForeColor = Color.White,
            AutoSize = true,
            Anchor = AnchorStyles.Left
        };

        Label qui = new Label
        {
            Text = DecrireUtilisateur(),
            ForeColor = Color.White,
            AutoSize = true,
            Anchor = AnchorStyles.Right,
            Margin = new Padding(0, 0, 16, 0)
        };

        Button deconnexion = Theme.Bouton("Se déconnecter", principal: false);
        deconnexion.Anchor = AnchorStyles.Right;
        deconnexion.Margin = new Padding(0);
        deconnexion.Click += (s, e) =>
        {
            Deconnexion = true;
            Close();
        };

        entete.Controls.Add(titre, 0, 0);
        entete.Controls.Add(qui, 1, 0);
        entete.Controls.Add(deconnexion, 2, 0);
        return entete;
    }

    private string DecrireUtilisateur()
    {
        string role = _utilisateur switch
        {
            PereNoel => "Père Noël",
            ChefAtelier => "Chef d'atelier",
            _ => "Lutin fabricant"
        };

        string texte = _utilisateur.Login + "  ·  " + role;

        if (_utilisateur is LutinFabricant lutin && lutin.Atelier != null)
            texte += "  ·  " + lutin.Atelier.Nom;

        return texte;
    }

    private Control CreerMenu()
    {
        FlowLayoutPanel menu = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.SapinFonce,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            Padding = new Padding(12, 16, 12, 12),
            Margin = new Padding(0)
        };

        Utilisateur utilisateur = _utilisateur;

        List<EntreeMenu> entrees = new List<EntreeMenu>
        {
            new EntreeMenu("Tableau de bord", Fonctionnalite.TableauDeBord,
                () => new VueTableauDeBord()),
            new EntreeMenu("Mes fabrications", Fonctionnalite.Fabrications,
                () => new VueMesFabrications((LutinFabricant)utilisateur)),
            new EntreeMenu("Lancer les fabrications", Fonctionnalite.LancementFabrication,
                () => new VueLancement((ChefAtelier)utilisateur)),
            new EntreeMenu("Stocks de matériaux", Fonctionnalite.Stocks,
                () => new VueStocks((ChefAtelier)utilisateur)),
            new EntreeMenu("Lettres au Père Noël", Fonctionnalite.TraitementLettres,
                () => new VueLettres((PereNoel)utilisateur)),
            new EntreeMenu("Catalogue de jouets", Fonctionnalite.Catalogue,
                () => new VueCatalogue((PereNoel)utilisateur)),
            new EntreeMenu("Comptes des lutins", Fonctionnalite.ComptesLutins,
                () => new VueComptes((PereNoel)utilisateur))
        };

        foreach (EntreeMenu entree in entrees)
        {
            // Les fonctionnalités interdites à ce profil n'apparaissent tout simplement pas.
            if (!_utilisateur.PeutAcceder(entree.Droit))
                continue;

            Button bouton = new Button
            {
                Text = entree.Texte,
                Size = new Size(224, 46),
                FlatStyle = FlatStyle.Flat,
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                ForeColor = Color.White,
                BackColor = Theme.SapinFonce,
                Font = Theme.Police,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 0, 0, 4),
                UseVisualStyleBackColor = false
            };
            bouton.FlatAppearance.BorderSize = 0;
            bouton.Click += (s, e) => Afficher(bouton, entree.Creer);

            _boutonsMenu.Add(bouton);
            menu.Controls.Add(bouton);
        }

        return menu;
    }

    private void Afficher(Button boutonClique, Func<VueBase> creer)
    {
        foreach (Button bouton in _boutonsMenu)
            bouton.BackColor = bouton == boutonClique ? Theme.Sapin : Theme.SapinFonce;

        foreach (Control ancien in _contenu.Controls.Cast<Control>().ToList())
        {
            _contenu.Controls.Remove(ancien);
            ancien.Dispose();
        }

        VueBase vue = creer();
        vue.Dock = DockStyle.Fill;
        _contenu.Controls.Add(vue);
        vue.ActualiserEnSecurite();
    }
}
