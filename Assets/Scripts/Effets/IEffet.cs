public interface IEffet
{
    float Duree { get; }
    string Nom { get; } // pour afficher le nom d'Effet reçu.
    bool VisseAdversaire { get; }   // true : l'effet touche l'adversaire (bombe)
    bool Clignote { get; }          // true : la voiture clignote pendant l'effet
    bool EstStockable { get; }      // true : gardé en réserve, utilisé par le joueur
    void Appliquer(Voiture voiture);   // au début de l'effet
    void Retirer(Voiture voiture);     // à la fin de l'effet
}