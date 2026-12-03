// Regroupe les commandes de conduite et d'utilisation des objets de la voiture.
public struct CommandesVoiture
{
    public bool Avancer; // Indique si la voiture doit avancer.
    public bool Reculer; // Indique si la voiture doit reculer.
    public bool Gauche; // Indique si la voiture doit tourner à gauche.
    public bool Droite; // Indique si la voiture doit tourner à droite.
    public bool Frein; // Indique si la voiture doit freiner.
    public bool Utiliser; // Indique si le joueur déclenche l'objet conservé en réserve.
}