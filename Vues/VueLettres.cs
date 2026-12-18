using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;
internal class VueLettres : VueBase
{
    private readonly PereNoel _pere;
    private readonly DataGridView _grilleLettres = Theme.CreerGrille();
    private readonly DataGridView _grilleJouets = Theme.CreerGrille();
    private readonly TextBox _message = new TextBox();
    private readonly Label _titreLettre = Theme.SousTitre("Aucune lettre à traiter");
    private readonly Button _boutonValider = Theme.Bouton("Accepter ce jouet");
    private readonly Button _boutonRefuser = Theme.Bouton("Refuser ce jouet", danger: true);
    private readonly Button _boutonToutValider = Theme.Bouton("Tout accepter", principal: false);
    private readonly Button _boutonToutRefuser = Theme.Bouton("Tout refuser", principal: false);

    public VueLettres(PereNoel pere)
    {
        _pere = pere;
        MettreAJourBoutons();

        TableLayoutPanel racine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        TableLayoutPanel corps = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0)
        };
        corps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36));
        corps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64));

        TableLayoutPanel gauche = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            Margin = new Padding(0, 0, 16, 0)
        };
        gauche.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gauche.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        gauche.Controls.Add(Theme.SousTitre("Lettres à traiter"), 0, 0);

        Theme.AjouterColonne(_grilleLettres, "Envoyée le", 55);
        Theme.AjouterColonne(_grilleLettres, "Jouets traités", 45);
        _grilleLettres.SelectionChanged += (s, e) => AfficherLettre();
        gauche.Controls.Add(_grilleLettres, 0, 1);

        TableLayoutPanel droite = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 5,
            Margin = new Padding(0)
        };
        droite.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        droite.RowStyles.Add(new RowStyle(SizeType.Absolute, 110));
        droite.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        droite.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        droite.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _message.Multiline = true;
        _message.ReadOnly = true;
        _message.ScrollBars = ScrollBars.Vertical;
        _message.Dock = DockStyle.Fill;
        _message.BackColor = Theme.Carte;
        _message.BorderStyle = BorderStyle.FixedSingle;
        _message.Font = Theme.Police;
        _message.Margin = new Padding(0);

        Theme.AjouterColonne(_grilleJouets, "Rang", 10);
        Theme.AjouterColonne(_grilleJouets, "Jouet", 45);
        Theme.AjouterColonne(_grilleJouets, "Catégorie", 25);
        Theme.AjouterColonne(_grilleJouets, "Statut", 25);
        _grilleJouets.SelectionChanged += (s, e) => MettreAJourBoutons();

        _boutonValider.Click += (s, e) => DecisionJouet(true);
        _boutonRefuser.Click += (s, e) => DecisionJouet(false);
        _boutonToutValider.Click += (s, e) => DecisionLettre(true);
        _boutonToutRefuser.Click += (s, e) => DecisionLettre(false);

        FlowLayoutPanel boutons = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(0, 8, 0, 0) };
        boutons.Controls.Add(_boutonValider);
        boutons.Controls.Add(_boutonRefuser);
        boutons.Controls.Add(_boutonToutValider);
        boutons.Controls.Add(_boutonToutRefuser);

        droite.Controls.Add(_titreLettre, 0, 0);
        droite.Controls.Add(_message, 0, 1);
        droite.Controls.Add(Theme.SousTitre("Jouets demandés, par ordre de préférence"), 0, 2);
        droite.Controls.Add(_grilleJouets, 0, 3);
        droite.Controls.Add(boutons, 0, 4);

        corps.Controls.Add(gauche, 0, 0);
        corps.Controls.Add(droite, 1, 0);

        racine.Controls.Add(EnTete("Lettres au Père Noël", BoutonActualiser()), 0, 0);
        racine.Controls.Add(corps, 0, 1);
        Controls.Add(racine);
    }

    public override void Actualiser()
    {
        int? lettreId = LettreSelectionnee()?.Id;
        int? ligneId = LigneSelectionnee()?.Id;

        _grilleLettres.Rows.Clear();

        foreach (Lettre lettre in _pere.ListerLettresATraiter())
        {
            int traites = lettre.Lignes.Count(l => l.Statut != StatutJouet.LettreRecue);
            int index = _grilleLettres.Rows.Add(lettre.DateEnvoi.ToString("dd/MM/yyyy HH:mm"),
                                                traites + " sur " + lettre.Lignes.Count);
            _grilleLettres.Rows[index].Tag = lettre;
        }

        if (lettreId != null)
            Theme.Selectionner(_grilleLettres, tag => tag is Lettre l && l.Id == lettreId);

        AfficherLettre();

        if (ligneId != null)
            Theme.Selectionner(_grilleJouets, tag => tag is LigneLettre l && l.Id == ligneId);

        MettreAJourBoutons();
    }

    private Lettre? LettreSelectionnee()
    {
        return Theme.Choix(_grilleLettres) as Lettre;
    }

    private LigneLettre? LigneSelectionnee()
    {
        return Theme.Choix(_grilleJouets) as LigneLettre;
    }

    private void AfficherLettre()
    {
        _grilleJouets.Rows.Clear();
        Lettre? lettre = LettreSelectionnee();

        if (lettre == null)
        {
            _titreLettre.Text = "Aucune lettre à traiter";
            _message.Text = "";
            MettreAJourBoutons();
            return;
        }

        _titreLettre.Text = "Lettre du " + lettre.DateEnvoi.ToString("dd/MM/yyyy");
        _message.Text = lettre.Message.Replace("\r\n", "\n").Replace("\n", Environment.NewLine);

        foreach (LigneLettre ligne in lettre.Lignes)
        {
            int index = _grilleJouets.Rows.Add(ligne.Rang, ligne.Jouet.Nom, ligne.Jouet.Categorie.Libelle, ligne.Statut.Libelle());
            _grilleJouets.Rows[index].Tag = ligne;

            if (ligne.Statut == StatutJouet.RefuseParPereNoel)
                Theme.MarquerAlerte(_grilleJouets.Rows[index]);
        }

        MettreAJourBoutons();
    }

    private void MettreAJourBoutons()
    {
        LigneLettre? ligne = LigneSelectionnee();
        bool jouetEnAttente = ligne != null && ligne.Statut == StatutJouet.LettreRecue;
        bool lettreEnAttente = LettreSelectionnee() != null && !LettreSelectionnee()!.EstTraitee();

        _boutonValider.Enabled = jouetEnAttente;
        _boutonRefuser.Enabled = jouetEnAttente;
        _boutonToutValider.Enabled = lettreEnAttente;
        _boutonToutRefuser.Enabled = lettreEnAttente;
    }

    private void DecisionJouet(bool accepter)
    {
        LigneLettre? ligne = LigneSelectionnee();
        if (ligne == null)
            return;

        Securiser(() =>
        {
            if (accepter)
                _pere.ValiderJouet(ligne);
            else
                _pere.RefuserJouet(ligne);
        });

        ActualiserEnSecurite();
    }

    private void DecisionLettre(bool accepter)
    {
        Lettre? lettre = LettreSelectionnee();
        if (lettre == null)
            return;

        string question = accepter
            ? "Accepter tous les jouets de cette lettre qui n'ont pas encore de réponse ?"
            : "Refuser tous les jouets de cette lettre qui n'ont pas encore de réponse ?";

        if (!Messages.Confirmer(question))
            return;

        Securiser(() =>
        {
            if (accepter)
                _pere.ValiderTousLesJouets(lettre);
            else
                _pere.RefuserTousLesJouets(lettre);
        });

        ActualiserEnSecurite();
    }
}
