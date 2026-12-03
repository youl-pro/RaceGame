public class EffetRalentisseur : IEffet
{
    private float facteur;
    public float Duree { get; }
    public string Nom => "Ralentisseur"; // afficher le nom du ralentisseur.
    public EffetRalentisseur(float facteur, float duree)
    {
        this.facteur = facteur;
        Duree = duree;
    }

    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(facteur); }
    public bool VisseAdversaire => false;
    public bool EstStockable => false;
    public bool Clignote => true;
    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); }
}