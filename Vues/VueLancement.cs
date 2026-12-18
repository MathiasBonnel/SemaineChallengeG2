using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;
internal class VueLancement : VueBase
{
    private readonly ChefAtelier _chef;
    private readonly DataGridView _grilleAFabriquer = Theme.CreerGrille();
    private readonly DataGridView _grilleEnCours = Theme.CreerGrille();
    private readonly ComboBox _listeLutins = Theme.Liste();
    private readonly Button _boutonLancer = Theme.Bouton("Lancer la fabrication");
    private readonly Button _boutonAffecter = Theme.Bouton("Affecter ce lutin");

    private List<LutinFabricant> _lutins = new List<LutinFabricant>();
    private List<LutinFabricant> _lutinsProposes = new List<LutinFabricant>();

    public VueLancement(ChefAtelier chef)
    {
        _chef = chef;
        _boutonLancer.Enabled = false;
        _boutonAffecter.Enabled = false;
        _listeLutins.Enabled = false;

        TableLayoutPanel racine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 7
        };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));     
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));  
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 50));     
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));      
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));  
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 50));       
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));          

        Theme.AjouterColonne(_grilleAFabriquer, "Jouet", 30);
        Theme.AjouterColonne(_grilleAFabriquer, "Catégorie", 20);
        Theme.AjouterColonne(_grilleAFabriquer, "Matériaux nécessaires", 35);
        Theme.AjouterColonne(_grilleAFabriquer, "Stock", 15);
        _grilleAFabriquer.SelectionChanged += (s, e) => _boutonLancer.Enabled = LigneSelectionnee() != null;

        Theme.AjouterColonne(_grilleEnCours, "Jouet", 35);
        Theme.AjouterColonne(_grilleEnCours, "Catégorie", 25);
        Theme.AjouterColonne(_grilleEnCours, "Statut", 20);
        Theme.AjouterColonne(_grilleEnCours, "Lutin affecté", 20);
        _grilleEnCours.SelectionChanged += (s, e) => ProposerLutins();

        _boutonLancer.Click += (s, e) => Lancer();
        _boutonAffecter.Click += (s, e) => Affecter();

        FlowLayoutPanel barreLancer = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        barreLancer.Controls.Add(_boutonLancer);

        _listeLutins.Dock = DockStyle.None;
        _listeLutins.Width = 320;
        _listeLutins.Margin = new Padding(0, 8, 12, 4);

        FlowLayoutPanel barreAffecter = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = false };
        Label etiquette = Theme.Etiquette("Lutin :");
        etiquette.Margin = new Padding(0, 14, 8, 0);
        barreAffecter.Controls.Add(etiquette);
        barreAffecter.Controls.Add(_listeLutins);
        barreAffecter.Controls.Add(_boutonAffecter);

        racine.Controls.Add(EnTete("Lancer les fabrications", BoutonActualiser()), 0, 0);
        racine.Controls.Add(Theme.SousTitre("Jouets validés, en attente de fabrication"), 0, 1);
        racine.Controls.Add(_grilleAFabriquer, 0, 2);
        racine.Controls.Add(barreLancer, 0, 3);
        racine.Controls.Add(Theme.SousTitre("Fabrications en cours"), 0, 4);
        racine.Controls.Add(_grilleEnCours, 0, 5);
        racine.Controls.Add(barreAffecter, 0, 6);
        Controls.Add(racine);
    }

    public override void Actualiser()
    {
        int? ligneId = LigneSelectionnee()?.Id;
        int? fabricationId = FabricationSelectionnee()?.Id;

        _lutins = _chef.ListerLutins();

        _grilleAFabriquer.Rows.Clear();
        foreach (LigneLettre ligne in _chef.ListerJouetsAFabriquer())
        {
            Jouet jouet = ligne.Jouet;
            string materiaux = string.Join(", ", jouet.Compositions.Select(c => c.Materiau.Nom + " ×" + c.QuantiteRequise));
            bool fabricable = jouet.EstFabricable();

            int index = _grilleAFabriquer.Rows.Add(jouet.Nom, jouet.Categorie.Libelle, materiaux,
                                                   fabricable ? "Suffisant" : "Insuffisant");
            _grilleAFabriquer.Rows[index].Tag = ligne;

            if (!fabricable)
                Theme.MarquerAlerte(_grilleAFabriquer.Rows[index]);
        }

        _grilleEnCours.Rows.Clear();
        foreach (Fabrication f in _chef.ListerFabrications())
        {
            int index = _grilleEnCours.Rows.Add(f.Ligne.Jouet.Nom, f.Ligne.Jouet.Categorie.Libelle, f.Statut.Libelle(),
                                                f.Lutin == null ? "— non affecté —" : f.Lutin.Login);
            _grilleEnCours.Rows[index].Tag = f;
        }

        if (ligneId != null)
            Theme.Selectionner(_grilleAFabriquer, tag => tag is LigneLettre l && l.Id == ligneId);

        if (fabricationId != null)
            Theme.Selectionner(_grilleEnCours, tag => tag is Fabrication f && f.Id == fabricationId);

        _boutonLancer.Enabled = LigneSelectionnee() != null;
        ProposerLutins();
    }

    private LigneLettre? LigneSelectionnee()
    {
        return Theme.Choix(_grilleAFabriquer) as LigneLettre;
    }

    private Fabrication? FabricationSelectionnee()
    {
        return Theme.Choix(_grilleEnCours) as Fabrication;
    }
    private void ProposerLutins()
    {
        _listeLutins.Items.Clear();
        _lutinsProposes = new List<LutinFabricant>();

        Fabrication? fabrication = FabricationSelectionnee();

        if (fabrication != null)
        {
            _lutinsProposes = _lutins
                .Where(l => l.Atelier != null && l.Atelier.PeutTraiter(fabrication.Ligne.Jouet))
                .ToList();

            foreach (LutinFabricant lutin in _lutinsProposes)
                _listeLutins.Items.Add(lutin.Login + "  —  " + lutin.Atelier!.Nom);

            int actuel = _lutinsProposes.FindIndex(l => fabrication.Lutin != null && l.Id == fabrication.Lutin.Id);
            if (actuel >= 0)
                _listeLutins.SelectedIndex = actuel;
            else if (_lutinsProposes.Count > 0)
                _listeLutins.SelectedIndex = 0;
        }

        _listeLutins.Enabled = _lutinsProposes.Count > 0;
        _boutonAffecter.Enabled = _lutinsProposes.Count > 0;
    }

    private void Lancer()
    {
        LigneLettre? ligne = LigneSelectionnee();
        if (ligne == null)
            return;

        Fabrication? lancee = null;

        if (!Securiser(() => lancee = _chef.LancerFabrication(ligne)))
        {
            ActualiserEnSecurite();
            return;
        }

        Messages.Info("La fabrication de « " + ligne.Jouet.Nom + " » est lancée. Les matériaux ont été retirés du stock.\n" +
                      "Affectez maintenant un lutin à cette fabrication.");

        ActualiserEnSecurite();

        if (lancee != null)
        {
            int id = lancee.Id;
            Theme.Selectionner(_grilleEnCours, tag => tag is Fabrication f && f.Id == id);
        }
    }

    private void Affecter()
    {
        Fabrication? fabrication = FabricationSelectionnee();
        int choix = _listeLutins.SelectedIndex;

        if (fabrication == null || choix < 0 || choix >= _lutinsProposes.Count)
        {
            Messages.Avertir("Sélectionnez une fabrication en cours, puis un lutin.");
            return;
        }

        LutinFabricant lutin = _lutinsProposes[choix];
        Securiser(() => _chef.AffecterLutin(fabrication, lutin));
        ActualiserEnSecurite();
    }
}
