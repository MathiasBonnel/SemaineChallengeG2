using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;
internal class VueCatalogue : VueBase
{
    private readonly PereNoel _pere;

    private readonly TextBox _recherche = Theme.ChampTexte();
    private readonly DataGridView _grilleJouets = Theme.CreerGrille();

    private readonly TextBox _nom = Theme.ChampTexte();
    private readonly TextBox _description = Theme.ChampTexte();
    private readonly TextBox _image = Theme.ChampTexte();
    private readonly ComboBox _categorie = Theme.Liste();
    private readonly ComboBox _tranche = Theme.Liste();

    private readonly DataGridView _grilleComposition = Theme.CreerGrille();
    private readonly ComboBox _materiau = Theme.Liste();
    private readonly NumericUpDown _quantite = new NumericUpDown();

    private readonly Button _boutonEnregistrer = Theme.Bouton("Enregistrer");
    private readonly Button _boutonSupprimer = Theme.Bouton("Supprimer", danger: true);

    private List<Jouet> _jouets = new List<Jouet>();
    private List<Composition> _composition = new List<Composition>();
    private Jouet? _courant;

    public VueCatalogue(PereNoel pere)
    {
        _pere = pere;
        _boutonSupprimer.Enabled = false;

        TableLayoutPanel racine = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        TableLayoutPanel corps = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = new Padding(0) };
        corps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42));
        corps.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58));
        corps.Controls.Add(CreerListe(), 0, 0);
        corps.Controls.Add(CreerFormulaire(), 1, 0);

        racine.Controls.Add(EnTete("Catalogue de jouets", BoutonActualiser()), 0, 0);
        racine.Controls.Add(corps, 0, 1);
        Controls.Add(racine);
    }

    private Control CreerListe()
    {
        TableLayoutPanel liste = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            Margin = new Padding(0, 0, 16, 0)
        };
        liste.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        liste.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        liste.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        Theme.AjouterColonne(_grilleJouets, "Jouet", 55);
        Theme.AjouterColonne(_grilleJouets, "Catégorie", 25);
        Theme.AjouterColonne(_grilleJouets, "Âge", 20);
        _grilleJouets.SelectionChanged += (s, e) => ChargerSelection();

        _recherche.TextChanged += (s, e) => RemplirListe();

        liste.Controls.Add(Theme.SousTitre("Rechercher un jouet par son nom"), 0, 0);
        liste.Controls.Add(_recherche, 0, 1);
        liste.Controls.Add(_grilleJouets, 0, 2);
        return liste;
    }

    private Control CreerFormulaire()
    {
        TableLayoutPanel f = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 9,
            Margin = new Padding(0)
        };
        f.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        f.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));       
        f.RowStyles.Add(new RowStyle(SizeType.Absolute, 80));      
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));          
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));       
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));           
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));          
        f.RowStyles.Add(new RowStyle(SizeType.Percent, 100));         
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));             
        f.RowStyles.Add(new RowStyle(SizeType.AutoSize));             

        _description.Multiline = true;
        _description.ScrollBars = ScrollBars.Vertical;

        f.Controls.Add(Theme.Etiquette("Nom"), 0, 0);
        f.Controls.Add(_nom, 1, 0);
        f.Controls.Add(Theme.Etiquette("Description"), 0, 1);
        f.Controls.Add(_description, 1, 1);
        f.Controls.Add(Theme.Etiquette("Image (chemin)"), 0, 2);
        f.Controls.Add(_image, 1, 2);
        f.Controls.Add(Theme.Etiquette("Catégorie"), 0, 3);
        f.Controls.Add(_categorie, 1, 3);
        f.Controls.Add(Theme.Etiquette("Âge conseillé"), 0, 4);
        f.Controls.Add(_tranche, 1, 4);

        Label titreComposition = Theme.SousTitre("Matériaux nécessaires pour fabriquer ce jouet");
        f.Controls.Add(titreComposition, 0, 5);
        f.SetColumnSpan(titreComposition, 2);

        Theme.AjouterColonne(_grilleComposition, "Matériau", 70);
        Theme.AjouterColonne(_grilleComposition, "Quantité", 30);
        f.Controls.Add(_grilleComposition, 0, 6);
        f.SetColumnSpan(_grilleComposition, 2);

        _materiau.Dock = DockStyle.None;
        _materiau.Width = 200;
        _materiau.Margin = new Padding(0, 8, 8, 4);

        _quantite.Minimum = 1;
        _quantite.Maximum = 100000;
        _quantite.Value = 1;
        _quantite.Width = 80;
        _quantite.Font = Theme.Police;
        _quantite.Margin = new Padding(0, 8, 8, 4);

        Button ajouter = Theme.Bouton("Ajouter", principal: false);
        ajouter.Click += (s, e) => AjouterMateriau();

        Button retirer = Theme.Bouton("Retirer la ligne", principal: false);
        retirer.Click += (s, e) => RetirerMateriau();

        FlowLayoutPanel barreMateriau = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true };
        barreMateriau.Controls.Add(_materiau);
        barreMateriau.Controls.Add(_quantite);
        barreMateriau.Controls.Add(ajouter);
        barreMateriau.Controls.Add(retirer);
        f.Controls.Add(barreMateriau, 0, 7);
        f.SetColumnSpan(barreMateriau, 2);

        Button nouveau = Theme.Bouton("Nouveau jouet", principal: false);
        nouveau.Click += (s, e) => NouveauJouet();
        _boutonEnregistrer.Click += (s, e) => Enregistrer();
        _boutonSupprimer.Click += (s, e) => Supprimer();

        FlowLayoutPanel actions = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoSize = true, WrapContents = true, Margin = new Padding(0, 8, 0, 0) };
        actions.Controls.Add(_boutonEnregistrer);
        actions.Controls.Add(nouveau);
        actions.Controls.Add(_boutonSupprimer);
        f.Controls.Add(actions, 0, 8);
        f.SetColumnSpan(actions, 2);

        return f;
    }

    public override void Actualiser()
    {
        int? idCourant = _courant?.Id;

        _jouets = Jouet.Lister();

        _categorie.DataSource = Categorie.ListerToutes();
        _categorie.DisplayMember = "Libelle";
        _tranche.DataSource = TrancheAge.ListerToutes();
        _tranche.DisplayMember = "Libelle";
        _materiau.DataSource = Materiau.ListerTous();
        _materiau.DisplayMember = "Nom";

        RemplirListe();

        if (idCourant != null)
            Theme.Selectionner(_grilleJouets, tag => tag is Jouet j && j.Id == idCourant);

        ChargerSelection();
    }

    private void RemplirListe()
    {
        string filtre = _recherche.Text.Trim();

        _grilleJouets.Rows.Clear();

        foreach (Jouet jouet in _jouets)
        {
            if (filtre.Length > 0 && !jouet.Nom.Contains(filtre, StringComparison.CurrentCultureIgnoreCase))
                continue;

            int index = _grilleJouets.Rows.Add(jouet.Nom, jouet.Categorie.Libelle, jouet.TrancheAge.Libelle);
            _grilleJouets.Rows[index].Tag = jouet;
        }
    }

    private void ChargerSelection()
    {
        Jouet? jouet = Theme.Choix(_grilleJouets) as Jouet;

        if (jouet == null)
            return;   

        _courant = jouet;
        _nom.Text = jouet.Nom;
        _description.Text = jouet.Description;
        _image.Text = jouet.Image;
        _categorie.SelectedIndex = IndexParId(_categorie, jouet.Categorie.Id);
        _tranche.SelectedIndex = IndexParId(_tranche, jouet.TrancheAge.Id);

        _composition = jouet.Compositions.Select(c => new Composition(c.Materiau, c.QuantiteRequise)).ToList();
        AfficherComposition();
        _boutonSupprimer.Enabled = true;
    }

    private static int IndexParId(ComboBox liste, int id)
    {
        for (int i = 0; i < liste.Items.Count; i++)
        {
            object element = liste.Items[i]!;

            if ((element is Categorie c && c.Id == id) || (element is TrancheAge t && t.Id == id))
                return i;
        }

        return liste.Items.Count > 0 ? 0 : -1;
    }

    private void NouveauJouet()
    {
        _courant = null;
        _grilleJouets.ClearSelection();
        _nom.Clear();
        _description.Clear();
        _image.Clear();
        _composition = new List<Composition>();
        AfficherComposition();

        if (_categorie.Items.Count > 0)
            _categorie.SelectedIndex = 0;

        if (_tranche.Items.Count > 0)
            _tranche.SelectedIndex = 0;

        _boutonSupprimer.Enabled = false;
        _nom.Focus();
    }

    private void AfficherComposition()
    {
        _grilleComposition.Rows.Clear();

        foreach (Composition c in _composition)
        {
            int index = _grilleComposition.Rows.Add(c.Materiau.Nom + " (" + c.Materiau.Unite + ")", c.QuantiteRequise);
            _grilleComposition.Rows[index].Tag = c;
        }
    }

    private void AjouterMateriau()
    {
        Materiau? materiau = _materiau.SelectedItem as Materiau;
        if (materiau == null)
            return;

        int quantite = (int)_quantite.Value;
        Composition? existante = _composition.FirstOrDefault(c => c.Materiau.Id == materiau.Id);

        if (existante != null)
            existante.QuantiteRequise = quantite;    
        else
            _composition.Add(new Composition(materiau, quantite));

        AfficherComposition();
    }

    private void RetirerMateriau()
    {
        Composition? selection = Theme.Choix(_grilleComposition) as Composition;
        if (selection == null)
            return;

        _composition.Remove(selection);
        AfficherComposition();
    }

    private void Enregistrer()
    {
        Categorie? categorie = _categorie.SelectedItem as Categorie;
        TrancheAge? tranche = _tranche.SelectedItem as TrancheAge;

        if (categorie == null || tranche == null)
        {
            Messages.Avertir("Choisissez une catégorie et une tranche d'âge.");
            return;
        }

        string nom = _nom.Text.Trim();
        Jouet? resultat = null;

        bool reussi = Securiser(() =>
        {
            if (_courant == null)
            {
                Jouet nouveau = new Jouet(0, nom, categorie, tranche);
                nouveau.Description = _description.Text.Trim();
                nouveau.Image = _image.Text.Trim();
                nouveau.Compositions.AddRange(_composition);
                _pere.AjouterJouet(nouveau);
                resultat = nouveau;
            }
            else
            {
                _courant.Nom = nom;
                _courant.Description = _description.Text.Trim();
                _courant.Image = _image.Text.Trim();
                _courant.Categorie = categorie;
                _courant.TrancheAge = tranche;
                _courant.Compositions.Clear();
                _courant.Compositions.AddRange(_composition);
                _pere.ModifierJouet(_courant);
                resultat = _courant;
            }
        });

        if (!reussi)
        {
            ActualiserEnSecurite();
            return;
        }

        int id = resultat!.Id;
        _courant = resultat;
        ActualiserEnSecurite();
        Theme.Selectionner(_grilleJouets, tag => tag is Jouet j && j.Id == id);
        Messages.Info("Le jouet « " + nom + " » a été enregistré.");
    }

    private void Supprimer()
    {
        if (_courant == null)
            return;

        Jouet aSupprimer = _courant;

        if (!Messages.Confirmer("Supprimer définitivement « " + aSupprimer.Nom + " » du catalogue ?"))
            return;

        if (Securiser(() => _pere.SupprimerJouet(aSupprimer)))
        {
            _courant = null;
            ActualiserEnSecurite();
            NouveauJouet();
        }
    }
}
