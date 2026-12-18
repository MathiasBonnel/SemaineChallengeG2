using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;
internal class VueStocks : VueBase
{
    private readonly ChefAtelier _chef;
    private readonly DataGridView _grille = Theme.CreerGrille();
    private readonly NumericUpDown _quantite = new NumericUpDown();
    private readonly Button _boutonAjouter = Theme.Bouton("Ajouter au stock");

    public VueStocks(ChefAtelier chef)
    {
        _chef = chef;
        _boutonAjouter.Enabled = false;

        TableLayoutPanel racine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Theme.AjouterColonne(_grille, "Matériau", 30);
        Theme.AjouterColonne(_grille, "Unité", 25);
        Theme.AjouterColonne(_grille, "Stock", 15);
        Theme.AjouterColonne(_grille, "Seuil minimal", 15);
        Theme.AjouterColonne(_grille, "État", 15);
        _grille.SelectionChanged += (s, e) => _boutonAjouter.Enabled = MateriauSelectionne() != null;

        _quantite.Minimum = 1;
        _quantite.Maximum = 1000000;
        _quantite.Value = 10;
        _quantite.Width = 110;
        _quantite.Font = Theme.Police;
        _quantite.Margin = new Padding(0, 8, 12, 4);

        _boutonAjouter.Click += (s, e) => Reapprovisionner();

        FlowLayoutPanel barre = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            WrapContents = false,
            Margin = new Padding(0, 12, 0, 0)
        };
        Label etiquette = Theme.Etiquette("Réapprovisionnement du matériau sélectionné, quantité reçue :");
        etiquette.Margin = new Padding(0, 14, 12, 0);
        barre.Controls.Add(etiquette);
        barre.Controls.Add(_quantite);
        barre.Controls.Add(_boutonAjouter);

        racine.Controls.Add(EnTete("Stocks de matériaux", BoutonActualiser()), 0, 0);
        racine.Controls.Add(_grille, 0, 1);
        racine.Controls.Add(barre, 0, 2);
        Controls.Add(racine);
    }

    public override void Actualiser()
    {
        int? idSelectionne = MateriauSelectionne()?.Id;

        List<Materiau> materiaux = _chef.ConsulterStocks();
        _grille.Rows.Clear();

        foreach (Materiau m in materiaux)
        {
            bool bas = m.EstSousSeuil();
            int index = _grille.Rows.Add(m.Nom, m.Unite, m.QuantiteStock, m.SeuilMinimal, bas ? "Stock bas" : "Correct");
            _grille.Rows[index].Tag = m;

            if (bas)
                Theme.MarquerAlerte(_grille.Rows[index]);
        }

        if (idSelectionne != null)
            Theme.Selectionner(_grille, tag => tag is Materiau m && m.Id == idSelectionne);

        _boutonAjouter.Enabled = MateriauSelectionne() != null;
    }

    private Materiau? MateriauSelectionne()
    {
        return Theme.Choix(_grille) as Materiau;
    }

    private void Reapprovisionner()
    {
        Materiau? materiau = MateriauSelectionne();
        if (materiau == null)
            return;

        int quantite = (int)_quantite.Value;
        Securiser(() => _chef.ModifierStock(materiau, quantite));
        ActualiserEnSecurite();
    }
}
