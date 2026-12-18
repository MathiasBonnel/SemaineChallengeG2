using AtelierLutins.Modeles;
using MySql.Data.MySqlClient;

namespace AtelierLutins.Vues;

internal class FormConnexion : Form
{
    private readonly TextBox _login = Theme.ChampTexte();
    private readonly TextBox _motDePasse = Theme.ChampTexte();
    private readonly Label _erreur = new Label();

    public Utilisateur? UtilisateurConnecte { get; private set; }

    public FormConnexion()
    {
        Text = "Connexion";
        ClientSize = new Size(420, 470);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Theme.Fond;
        Font = Theme.Police;

        Label titre = new Label
        {
            Text = "Atelier du Père Noël",
            Font = new Font("Segoe UI Semibold", 20f),
            ForeColor = Color.White,
            BackColor = Theme.Sapin,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 110
        };

        Label sousTitre = new Label
        {
            Text = "Poste de commandes des lutins",
            ForeColor = Theme.TexteDiscret,
            TextAlign = ContentAlignment.MiddleCenter,
            Dock = DockStyle.Top,
            Height = 40
        };

        Label etiquetteLogin = Theme.Etiquette("Identifiant");
        etiquetteLogin.Location = new Point(40, 175);

        _login.Dock = DockStyle.None;
        _login.Location = new Point(40, 200);
        _login.Size = new Size(340, 28);

        Label etiquetteMdp = Theme.Etiquette("Mot de passe");
        etiquetteMdp.Location = new Point(40, 240);

        _motDePasse.Dock = DockStyle.None;
        _motDePasse.Location = new Point(40, 265);
        _motDePasse.Size = new Size(340, 28);
        _motDePasse.UseSystemPasswordChar = true;

        _erreur.ForeColor = Theme.Rouge;
        _erreur.Location = new Point(40, 305);
        _erreur.Size = new Size(340, 40);

        Button connexion = Theme.Bouton("Se connecter");
        connexion.AutoSize = false;
        connexion.Location = new Point(40, 355);
        connexion.Size = new Size(340, 42);
        connexion.Click += (s, e) => SeConnecter();

        Button quitter = Theme.Bouton("Quitter", principal: false);
        quitter.AutoSize = false;
        quitter.Location = new Point(40, 407);
        quitter.Size = new Size(340, 36);
        quitter.DialogResult = DialogResult.Cancel;

        Controls.Add(sousTitre);
        Controls.Add(titre);
        Controls.Add(etiquetteLogin);
        Controls.Add(_login);
        Controls.Add(etiquetteMdp);
        Controls.Add(_motDePasse);
        Controls.Add(_erreur);
        Controls.Add(connexion);
        Controls.Add(quitter);

        AcceptButton = connexion;
        CancelButton = quitter;
    }

    private void SeConnecter()
    {
        _erreur.Text = "";

        if (_login.Text.Trim().Length == 0 || _motDePasse.Text.Length == 0)
        {
            _erreur.Text = "Saisissez votre identifiant et votre mot de passe.";
            return;
        }

        try
        {
            Utilisateur? utilisateur = Utilisateur.Connecter(_login.Text.Trim(), _motDePasse.Text);

            if (utilisateur == null)
            {
                _erreur.Text = "Identifiant ou mot de passe incorrect.";
                _motDePasse.Clear();
                _motDePasse.Focus();
                return;
            }

            UtilisateurConnecte = utilisateur;
            DialogResult = DialogResult.OK;
        }
        catch (MySqlException)
        {
            _erreur.Text = "La base de données est injoignable.";
        }
    }
}
