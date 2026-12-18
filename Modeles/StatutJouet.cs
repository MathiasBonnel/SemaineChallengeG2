namespace AtelierLutins.Modeles;

public enum StatutJouet
{
    LettreRecue = 1,
    ValideParPereNoel = 2,
    EnFabrication = 3,
    Fabrique = 4,
    Emballe = 5,
    RefuseParPereNoel = 8
}

public static class StatutJouetExtensions
{
    public static string Libelle(this StatutJouet statut)
    {
        return statut switch
        {
            StatutJouet.LettreRecue => "Lettre reçue",
            StatutJouet.ValideParPereNoel => "Validé par le Père Noël",
            StatutJouet.EnFabrication => "En fabrication",
            StatutJouet.Fabrique => "Fabriqué",
            StatutJouet.Emballe => "Emballé",
            StatutJouet.RefuseParPereNoel => "Refusé par le Père Noël",
            _ => statut.ToString()
        };
    }
}
