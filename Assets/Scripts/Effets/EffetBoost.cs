using UnityEngine;
public class EffetBoost : IEffet
{
    private float facteur;
    public float Duree { get; }

    public EffetBoost(float facteur, float duree)
    {
        this.facteur = facteur;
        Duree = duree;
    }

    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(facteur); }
    public bool VisseAdversaire => false;
    public bool EstStockable => true;
    public bool Clignote => false;
    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); }
}