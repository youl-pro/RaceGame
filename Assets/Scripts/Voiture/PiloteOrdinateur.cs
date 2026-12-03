public class PiloteOrdinateur
{
    private float seuilVirage = 8f; // Angle minimal pour commencer à tourner.
    private float angleSerre = 60f; // Angle à partir duquel le pilote freine dans un virage.
    private float angleMoyen = 30f; // Angle à partir duquel le pilote relâche l'accélérateur.

    // Détermine les commandes de la voiture selon l'angle du virage et sa vitesse.
    public CommandesVoiture Decider(float angle, float vitesse)
    {
        CommandesVoiture c = new CommandesVoiture(); // Crée un nouvel ensemble de commandes.

        if (angle > seuilVirage) c.Droite = true; // Tourne à droite si l'angle dépasse le seuil.
        else if (angle < -seuilVirage) c.Gauche = true; // Tourne à gauche si l'angle est inférieur au seuil négatif.

        float ecart = angle < 0f ? -angle : angle; // Calcule la valeur absolue de l'angle.

        if (ecart > angleSerre && vitesse > 8f) c.Frein = true; // Freine dans un virage serré si la vitesse est élevée.
        else if (ecart > angleMoyen && vitesse > 12f) { } // Ne donne aucune commande pour relâcher l'accélérateur.
        else c.Avancer = true; // Accélère lorsque les conditions de freinage ne sont pas réunies.

        return c; // Retourne les commandes décidées pour la voiture.
    }
}