using System.Drawing;
using System.Windows.Forms;

namespace AtelierLutins.Vues;

internal static class Theme
{
    public static readonly Color Fond = Color.FromArgb(244, 246, 243);
    public static readonly Color Carte = Color.White;
    public static readonly Color Sapin = Color.FromArgb(20, 90, 55);
    public static readonly Color SapinFonce = Color.FromArgb(14, 62, 38);
    public static readonly Color Rouge = Color.FromArgb(179, 38, 30);
    public static readonly Color Texte = Color.FromArgb(31, 42, 36);
    public static readonly Color TexteDiscret = Color.FromArgb(100, 112, 105);
    public static readonly Color Ligne = Color.FromArgb(214, 220, 215);
    public static readonly Color Selection = Color.FromArgb(214, 232, 221);
    public static readonly Color AlerteFond = Color.FromArgb(253, 232, 230);

    public static readonly Font Police = new Font("Segoe UI", 10f);
    public static readonly Font PoliceGras = new Font("Segoe UI", 10f, FontStyle.Bold);
    public static readonly Font PoliceTitre = new Font("Segoe UI Semibold", 18f);
    public static readonly Font PoliceChiffre = new Font("Segoe UI Semibold", 28f);

    public static Label Titre(string texte)
    {
        return new Label
        {
            Text = texte,
            Font = PoliceTitre,
            ForeColor = Sapin,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 0, 0, 4)
        };
    }

    public static Label SousTitre(string texte)
    {
        return new Label
        {
            Text = texte,
            Font = PoliceGras,
            ForeColor = Texte,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 8, 0, 4)
        };
    }

    public static Label Etiquette(string texte)
    {
        return new Label
        {
            Text = texte,
            ForeColor = TexteDiscret,
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            Margin = new Padding(0, 6, 8, 6)
        };
    }

    public static Button Bouton(string texte, bool principal = true, bool danger = false)
    {
        Button bouton = new Button
        {
            Text = texte,
            AutoSize = true,
            MinimumSize = new Size(120, 36),
            Padding = new Padding(10, 0, 10, 0),
            FlatStyle = FlatStyle.Flat,
            Cursor = Cursors.Hand,
            Font = Police,
            Margin = new Padding(0, 4, 8, 4),
            UseVisualStyleBackColor = false
        };

        bouton.FlatAppearance.BorderSize = 0;

        if (danger)
        {
            bouton.BackColor = Rouge;
            bouton.ForeColor = Color.White;
        }
        else if (principal)
        {
            bouton.BackColor = Sapin;
            bouton.ForeColor = Color.White;
        }
        else
        {
            bouton.BackColor = Color.FromArgb(225, 231, 226);
            bouton.ForeColor = Texte;
        }

        Color fond = bouton.BackColor;
        Color encre = bouton.ForeColor;
        bouton.EnabledChanged += (s, e) =>
        {
            bouton.BackColor = bouton.Enabled ? fond : Color.FromArgb(218, 223, 219);
            bouton.ForeColor = bouton.Enabled ? encre : Color.FromArgb(125, 135, 129);
        };

        return bouton;
    }

    public static DataGridView CreerGrille()
    {
        DataGridView grille = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            AllowUserToResizeRows = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            MultiSelect = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Carte,
            BorderStyle = BorderStyle.None,
            CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
            GridColor = Ligne,
            EnableHeadersVisualStyles = false,
            ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
            ColumnHeadersHeight = 38,
            Font = Police,
            Margin = new Padding(0)
        };

        grille.RowTemplate.Height = 34;
        grille.ColumnHeadersDefaultCellStyle.BackColor = Sapin;
        grille.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
        grille.ColumnHeadersDefaultCellStyle.SelectionBackColor = Sapin;
        grille.ColumnHeadersDefaultCellStyle.Font = PoliceGras;
        grille.DefaultCellStyle.ForeColor = Texte;
        grille.DefaultCellStyle.SelectionBackColor = Selection;
        grille.DefaultCellStyle.SelectionForeColor = Texte;
        return grille;
    }

    public static void AjouterColonne(DataGridView grille, string titre, float poids = 100)
    {
        int index = grille.Columns.Add("col" + grille.Columns.Count, titre);
        grille.Columns[index].FillWeight = poids;
    }

    public static void MarquerAlerte(DataGridViewRow ligne)
    {
        ligne.DefaultCellStyle.BackColor = AlerteFond;
        ligne.DefaultCellStyle.ForeColor = Rouge;
    }

    public static object? Choix(DataGridView grille)
    {
        return grille.SelectedRows.Count > 0 ? grille.SelectedRows[0].Tag : null;
    }

    public static void Selectionner(DataGridView grille, Func<object?, bool> condition)
    {
        foreach (DataGridViewRow ligne in grille.Rows)
        {
            if (condition(ligne.Tag))
            {
                grille.CurrentCell = ligne.Cells[0];
                ligne.Selected = true;
                return;
            }
        }
    }

    public static TextBox ChampTexte()
    {
        return new TextBox
        {
            Dock = DockStyle.Fill,
            Font = Police,
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 4, 0, 4)
        };
    }

    public static ComboBox Liste()
    {
        return new ComboBox
        {
            Dock = DockStyle.Fill,
            Font = Police,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            Margin = new Padding(0, 4, 0, 4)
        };
    }
}

internal static class Messages
{
    private const string Titre = "Atelier du Père Noël";

    public static void Info(string message)
    {
        MessageBox.Show(message, Titre, MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    public static void Avertir(string message)
    {
        MessageBox.Show(message, Titre, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    public static void Erreur(string message)
    {
        MessageBox.Show(message, Titre, MessageBoxButtons.OK, MessageBoxIcon.Error);
    }

    public static bool Confirmer(string message)
    {
        return MessageBox.Show(message, Titre, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
    }
}
