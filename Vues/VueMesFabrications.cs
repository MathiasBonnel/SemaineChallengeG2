using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;
internal class VueMesFabrications : VueBase
{
    private readonly LutinFabricant _lutin;
    private readonly DataGridView _grille = Theme.CreerGrille();
    private readonly Button _boutonAvancer = Theme.Bouton("Passer au statut suivant");

    public VueMesFabrications(LutinFabricant lutin)
    {
        _lutin = lutin;

        TableLayoutPanel racine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3
        };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Theme.AjouterColonne(_grille, "Jouet", 40);
        Theme.AjouterColonne(_grille, "Catégorie", 25);
        Theme.AjouterColonne(_grille, "Statut", 20);
        Theme.AjouterColonne(_grille, "Dernière mise à jour", 20);
        _grille.SelectionChanged += (s, e) => MettreAJourBouton();

        _boutonAvancer.Click += (s, e) => AvancerStatut();

        racine.Controls.Add(EnTete("Mes fabrications", BoutonActualiser()), 0, 0);
        racine.Controls.Add(_grille, 0, 1);
        racine.Controls.Add(_boutonAvancer, 0, 2);
        Controls.Add(racine);
    }

    public override void Actualiser()
    {
        int? idSelectionne = FabricationSelectionnee()?.Id;

        List<Fabrication> fabrications = _lutin.ConsulterFabrications();
        _grille.Rows.Clear();

        foreach (Fabrication f in fabrications)
        {
            int index = _grille.Rows.Add(f.Ligne.Jouet.Nom, f.Ligne.Jouet.Categorie.Libelle,
                                         f.Statut.Libelle(), f.DateMaj.ToString("dd/MM/yyyy HH:mm"));
            _grille.Rows[index].Tag = f;
        }

        if (idSelectionne != null)
            Theme.Selectionner(_grille, tag => tag is Fabrication f && f.Id == idSelectionne);

        MettreAJourBouton();
    }

    private Fabrication? FabricationSelectionnee()
    {
        return Theme.Choix(_grille) as Fabrication;
    }

    private static StatutJouet? StatutSuivant(Fabrication f)
    {
        switch (f.Statut)
        {
            case StatutJouet.EnFabrication:
                return StatutJouet.Fabrique;
            case StatutJouet.Fabrique:
                return StatutJouet.Emballe;
            default:
                return null;
        }
    }

    private void MettreAJourBouton()
    {
        Fabrication? f = FabricationSelectionnee();
        StatutJouet? suivant = f == null ? null : StatutSuivant(f);

        _boutonAvancer.Enabled = suivant != null;
        _boutonAvancer.Text = suivant == null
            ? "Passer au statut suivant"
            : "Marquer comme « " + suivant.Value.Libelle() + " »";
    }

    private void AvancerStatut()
    {
        Fabrication? f = FabricationSelectionnee();
        StatutJouet? suivant = f == null ? null : StatutSuivant(f);

        if (f == null || suivant == null)
            return;

        Securiser(() => _lutin.ChangerStatut(f, suivant.Value));
        ActualiserEnSecurite();
    }
}
