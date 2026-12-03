
// Définit les actions de déplacement qu'une classe doit obligatoirement implémenter.
public interface IDeplacable
{
    void Avancer(float deltaTime); // Définit le comportement pour avancer.
    void Reculer(float deltaTime); // Définit le comportement pour reculer.

    float TournerGauche(float deltaTime); // Calcule l'angle de rotation vers la gauche.
    float TournerDroite(float deltaTime); // Calcule l'angle de rotation vers la droite.

    void Freiner(float deltaTime); // Définit le comportement pour freiner.
    void Decelerer(float deltaTime); // Définit le comportement pour ralentir progressivement.

    float Deplacer(float deltaTime); // Calcule le déplacement selon la vitesse et le temps écoulé.
}