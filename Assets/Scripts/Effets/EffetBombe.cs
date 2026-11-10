using UnityEngine;
public class EffetBombe : IEffet
{
    public float Duree { get; }

    public EffetBombe(float duree) { Duree = duree; }
    public bool VisseAdversaire => true;
    public bool EstStockable => true;
    public bool Clignote => false;
    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(0f); }   // immobilisée
    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); }
}