// Classe qui représente une pénalité immobilisant temporairement la voiture et qui implémente IEffet.
public class EffetPenalite : IEffet
{
    public float Duree { get; } // Définit la durée pendant laquelle la pénalité est active.

    public string Nom => "Pénalité"; // afficher la penalité.
    public bool VisseAdversaire => false; // Indique que la pénalité ne vise pas directement l'adversaire.

    public bool EstStockable => false; // Indique que la pénalité s'applique immédiatement et ne peut pas être stockée.

    public bool Clignote => true; // Indique que la voiture clignote pendant la pénalité.

    public EffetPenalite(float duree) { Duree = duree; } // Constructeur qui initialise la durée de la pénalité.

    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(0f); } // Immobilise la voiture en mettant son multiplicateur de vitesse à zéro.

    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); } // Rétablit le multiplicateur de vitesse normal à la fin de la pénalité.
}