using AtelierLutins.Modeles;

namespace AtelierLutins.Vues;

internal class VueTableauDeBord : VueBase
{
    private readonly Label _lettresRecues = new Label();
    private readonly Label _lettresATraiter = new Label();
    private readonly Label _jouetsAFabriquer = new Label();
    private readonly Label _jouetsAEmballer = new Label();
    private readonly Label _jouetsPrets = new Label();
    private readonly DataGridView _grilleMateriaux = Theme.CreerGrille();

    public VueTableauDeBord()
    {
        TableLayoutPanel racine = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4
        };
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Absolute, 130));
        racine.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        racine.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        racine.Controls.Add(EnTete("Tableau de bord", BoutonActualiser()), 0, 0);
        racine.Controls.Add(CreerCartes(), 0, 1);
        racine.Controls.Add(Theme.SousTitre("État des matériaux"), 0, 2);

        Theme.AjouterColonne(_grilleMateriaux, "Matériau", 35);
        Theme.AjouterColonne(_grilleMateriaux, "Unité", 25);
        Theme.AjouterColonne(_grilleMateriaux, "Stock", 15);
        Theme.AjouterColonne(_grilleMateriaux, "Seuil minimal", 15);
        Theme.AjouterColonne(_grilleMateriaux, "État", 20);
        racine.Controls.Add(_grilleMateriaux, 0, 3);

        Controls.Add(racine);
    }

    private Control CreerCartes()
    {
        TableLayoutPanel cartes = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 5,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };

        for (int i = 0; i < 5; i++)
            cartes.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20));

        cartes.Controls.Add(CreerCarte("Lettres reçues", _lettresRecues, Theme.Sapin), 0, 0);
        cartes.Controls.Add(CreerCarte("Lettres à traiter", _lettresATraiter, Theme.Rouge), 1, 0);
        cartes.Controls.Add(CreerCarte("Jouets à fabriquer", _jouetsAFabriquer, Theme.Sapin), 2, 0);
        cartes.Controls.Add(CreerCarte("Jouets à emballer", _jouetsAEmballer, Theme.Sapin), 3, 0);
        cartes.Controls.Add(CreerCarte("Jouets prêts pour la distribution", _jouetsPrets, Theme.Sapin), 4, 0);
        return cartes;
    }

    private static Panel CreerCarte(string legende, Label chiffre, Color couleurChiffre)
    {
        Panel carte = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Theme.Carte,
            Margin = new Padding(0, 0, 12, 0),
            Padding = new Padding(16, 10, 16, 10)
        };

        Label texte = new Label
        {
            Text = legende,
            Dock = DockStyle.Fill,
            ForeColor = Theme.TexteDiscret,
            TextAlign = ContentAlignment.TopLeft
        };

        chiffre.Text = "–";
        chiffre.Dock = DockStyle.Top;
        chiffre.Height = 64;
        chiffre.Font = Theme.PoliceChiffre;
        chiffre.ForeColor = couleurChiffre;
        chiffre.TextAlign = ContentAlignment.MiddleLeft;
        carte.Controls.Add(texte);
        carte.Controls.Add(chiffre);
        return carte;
    }

    public override void Actualiser()
    {
        TableauDeBord tableau = new TableauDeBord();
        tableau.Calculer();

        _lettresRecues.Text = tableau.LettresRecues.ToString();
        _lettresATraiter.Text = tableau.LettresATraiter.ToString();
        _jouetsAFabriquer.Text = tableau.JouetsAFabriquer.ToString();
        _jouetsAEmballer.Text = tableau.JouetsAEmballer.ToString();
        _jouetsPrets.Text = tableau.JouetsPrets.ToString();

        _grilleMateriaux.Rows.Clear();

        foreach (Materiau materiau in tableau.Materiaux)
        {
            bool bas = materiau.EstSousSeuil();
            int index = _grilleMateriaux.Rows.Add(materiau.Nom, materiau.Unite, materiau.QuantiteStock,
                                                  materiau.SeuilMinimal, bas ? "Stock bas" : "Correct");

            if (bas)
                Theme.MarquerAlerte(_grilleMateriaux.Rows[index]);
        }
    }
}
