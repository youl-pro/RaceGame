public class PiloteOrdinateur
{
    private float seuilVirage = 8f;    // en dessous de cet angle (degrés), on roule droit
    private float angleSerre = 60f;    // virage serré : on freine
    private float angleMoyen = 30f;    // virage moyen : on lâche l'accélérateur

    // angle > 0 : le repère est à droite, angle < 0 : à gauche
    public CommandesVoiture Decider(float angle, float vitesse)
    {
        CommandesVoiture c = new CommandesVoiture();

        if (angle > seuilVirage) c.Droite = true;
        else if (angle < -seuilVirage) c.Gauche = true;

        float ecart = angle < 0f ? -angle : angle;

        if (ecart > angleSerre && vitesse > 8f) c.Frein = true;
        else if (ecart > angleMoyen && vitesse > 12f) { }   // relâche l'accélérateur
        else c.Avancer = true;

        return c;
    }
}