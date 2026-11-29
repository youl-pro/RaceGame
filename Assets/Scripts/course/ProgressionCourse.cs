public class ProgressionCourse
{
    private int prochainPoint;        // numéro du prochain point attendu (0, 1, 2...)
    private int nombrePoints;

    public bool Terminee { get; private set; }

    public ProgressionCourse(int nombrePoints) { this.nombrePoints = nombrePoints; }

    // vrai seulement si c'est le bon point, dans l'ordre
    public bool FranchirPoint(int numero)
    {
        if (Terminee || numero != prochainPoint) return false;
        prochainPoint++;
        return true;
    }

    // vrai seulement si tous les points ont été franchis
    public bool FranchirArrivee()
    {
        if (Terminee || prochainPoint < nombrePoints) return false;
        Terminee = true;
        return true;
    }
}