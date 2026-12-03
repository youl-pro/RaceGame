// Classe indépendante de Unity qui gère la progression d'une voiture dans une course.
public class ProgressionCourse
{
    private int prochainPoint; // Stocke le numéro du prochain point de contrôle que la voiture doit franchir.

    private int nombrePoints; // Stocke le nombre total de points de contrôle à franchir avant l'arrivée.

    public bool Terminee { get; private set; } // Indique si la voiture a terminé la course, modifiable uniquement depuis cette classe.

    public ProgressionCourse(int nombrePoints) // Constructeur qui reçoit le nombre total de points de contrôle du circuit.
    {
        this.nombrePoints = nombrePoints; // Enregistre le nombre de points de contrôle à franchir.
    }

    // Retourne vrai uniquement si la voiture franchit les points de contrôle dans le bon ordre.
    public bool FranchirPoint(int numero)
    {
        if (Terminee || numero != prochainPoint) return false; // Refuse le point si la course est terminée ou si le numéro n'est pas celui attendu.

        prochainPoint++; // Passe au prochain numéro de point de contrôle attendu.

        return true; // Confirme que le point a été franchi correctement.
    }

    // Retourne vrai uniquement si tous les points de contrôle ont été franchis.
    public bool FranchirArrivee()
    {
        if (Terminee || prochainPoint < nombrePoints) return false; // Refuse l'arrivée si la course est terminée ou s'il reste des points à franchir.

        Terminee = true; // Indique que la voiture a terminé correctement la course.

        return true; // Confirme que la voiture a terminé la course.
    }
}