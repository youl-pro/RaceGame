public class EffetPenalite : IEffet
{
    public float Duree { get; }
    public bool VisseAdversaire => false;
    public bool EstStockable => false;   // la pénalité s'applique tout de suite
    public bool Clignote => true;

    public EffetPenalite(float duree) { Duree = duree; }

    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(0f); }   // immobilisée
    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); }
}