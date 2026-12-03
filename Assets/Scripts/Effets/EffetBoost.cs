// Classe qui représente un effet d'accélération et qui implémente l'interface IEffet.
public class EffetBoost : IEffet
{
    private float facteur; // Stocke le multiplicateur utilisé pour augmenter la vitesse de la voiture.
    public  string Nom => "Boost"; // affichage du nom.
    public float Duree { get; } // Définit la durée pendant laquelle le boost reste actif.

    public EffetBoost(float facteur, float duree) // Constructeur qui reçoit le facteur d'accélération et la durée du boost.
    {
        this.facteur = facteur; // Enregistre le facteur d'accélération reçu.
        Duree = duree; // Enregistre la durée du boost.
    }

    public void Appliquer(Voiture voiture) { voiture.DefinirMultiplicateur(facteur); } // Augmente la vitesse de la voiture en appliquant le multiplicateur.

    public bool VisseAdversaire => false; // Indique que le boost ne vise pas l'adversaire.

    public bool EstStockable => true; // Indique que le boost peut être conservé en réserve pour être utilisé plus tard.

    public bool Clignote => false; // Indique que la voiture ne clignote pas pendant le boost.

    public void Retirer(Voiture voiture) { voiture.DefinirMultiplicateur(1f); } // Rétablit la vitesse normale lorsque le boost se termine.
}