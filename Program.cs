using AtelierLutins.Modeles;
using AtelierLutins.Vues;

namespace AtelierLutins;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        if (!ConnexionSql.Tester())
        {
            MessageBox.Show(
                "Impossible de joindre la base de données.\n\n" +
                "Vérifiez que MySQL est démarré (Laragon) et que la chaîne de connexion de ConnexionSql.cs est correcte.",
                "Atelier du Père Noël", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }
        while (true)
        {
            Utilisateur? utilisateur;

            using (FormConnexion connexion = new FormConnexion())
            {
                if (connexion.ShowDialog() != DialogResult.OK)
                    return;

                utilisateur = connexion.UtilisateurConnecte;
            }

            if (utilisateur == null)
                return;

            FormPrincipal principal = new FormPrincipal(utilisateur);
            Application.Run(principal);

            if (!principal.Deconnexion)
                return;
        }
    }
}
