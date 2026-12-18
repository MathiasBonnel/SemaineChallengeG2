namespace AtelierLutins.Modeles;
public class Composition
{
    public Materiau Materiau { get; set; }
    public int QuantiteRequise { get; set; }

    public Composition(Materiau materiau, int quantiteRequise)
    {
        Materiau = materiau;
        QuantiteRequise = quantiteRequise;
    }
}
