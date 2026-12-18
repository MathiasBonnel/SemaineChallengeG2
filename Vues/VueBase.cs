using MySql.Data.MySqlClient;

namespace AtelierLutins.Vues;
internal abstract class VueBase : UserControl
{
    protected VueBase()
    {
        BackColor = Theme.Fond;
        Font = Theme.Police;
        Padding = new Padding(24);
    }
    public abstract void Actualiser();
    public void ActualiserEnSecurite()
    {
        Securiser(Actualiser);
    }

    protected bool Securiser(Action action)
    {
        try
        {
            action();
            return true;
        }
        catch (InvalidOperationException ex)
        {
            Messages.Avertir(ex.Message);
        }
        catch (ArgumentException ex)
        {
            Messages.Avertir(ex.Message);
        }
        catch (MySqlException ex)
        {
            Messages.Erreur("Erreur de base de données : " + ex.Message);
        }

        return false;
    }

    protected static TableLayoutPanel EnTete(string titre, Button? bouton = null)
    {
        TableLayoutPanel ligne = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            ColumnCount = 2,
            RowCount = 1,
            Margin = new Padding(0, 0, 0, 12)
        };

        ligne.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        ligne.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        ligne.Controls.Add(Theme.Titre(titre), 0, 0);

        if (bouton != null)
        {
            bouton.Anchor = AnchorStyles.Right;
            ligne.Controls.Add(bouton, 1, 0);
        }

        return ligne;
    }

    protected Button BoutonActualiser()
    {
        Button bouton = Theme.Bouton("Actualiser", principal: false);
        bouton.Click += (s, e) => ActualiserEnSecurite();
        return bouton;
    }
}
