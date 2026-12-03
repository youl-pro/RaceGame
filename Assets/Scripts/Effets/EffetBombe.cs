// Classe qui représente une bombe et qui implémente l'interface IEffet.
public class EffetBombe : IEffet
{
    public float Duree { get; } // Définit la durée pendant laquelle la bombe affecte la voiture.
    public string Nom => "Bombe"; // afficher le nom Bombe.
    public EffetBombe(float duree) { Duree = duree; } // Constructeur qui initialise la durée de la bombe.

    public bool VisseAdversaire => true; // Indique que la bombe est destinée à toucher la voiture adverse.

    public bool EstStockable => true; // Indique que la bombe peut être conservée en réserve pour être utilisée plus tard.

    public bool Clignote => true; // Indique que la voiture touchée clignote pendant l'effet de la bombe.

    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(0f); } // Immobilise temporairement la voiture touchée.

    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); } // Rétablit le multiplicateur de vitesse normal à la fin de l'effet.
}