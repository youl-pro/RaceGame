
using UnityEngine;


public class Voiture : IDeplacable

{

    private string nom;

    private float vitesse;        // vitesse actuelle, varie dynamiquement
    private float vitesseMax;     // vitesse maximale atteignable
    private float vitesseRotation;
    private float tauxFreinage;
    private float tauxAcceleration = 4f; // à quelle vitesse elle accélère
    private float sens = 1f; // 1 vers avant, -1 vers l'arriere.
    private float multiplicateurVitesse = 1f; // 1 vitesse normale, 1.5 (pour Boost par exemple, elle peut faire depasser la limite de vitesse lors d'un effet)
    private float tempsEffetRestant = 0; 
    private Transform transform; // on utilise transform pour eviter d'utiliser comme heritage la classe MonoBehaviour
    private float tauxDeceleration = 6f;   // nouveau, pour ralentir quand on relâche
    private IEffet effetActif;
    public IEffet EffetActif => effetActif;
    bool Clignote { get; }
    public Voiture(string nom, float vitesseMax, float vitesseRotation, float tauxFreinage, Transform transform)
    {
        this.transform = transform;
        this.nom = nom;
        this.vitesseMax = vitesseMax;
        this.vitesse = 0f; // commence à l'arrêt
        this.vitesseRotation = vitesseRotation;
        this.tauxFreinage = tauxFreinage;
    }

    private IEffet reserve;
    public IEffet Reserve => reserve;

    public void Stocker(IEffet effet)
    {
        reserve = effet;   // remplace l'objet précédent
    }

    public IEffet PrendreReserve()
    {
        IEffet effet = reserve;
        reserve = null;
        return effet;
    }

    public void DefinirMultiplicateur(float facteur)
    {
        multiplicateurVitesse = facteur;
    }

    public void RecevoirEffet(IEffet effet)
    {
        effetActif?.Retirer(this);       // un seul effet à la fois : le nouveau remplace l'ancien
        effetActif = effet;
        tempsEffetRestant = effet.Duree;
        effet.Appliquer(this);
    }

    public void MettreAJourEffets()
    {
        if (effetActif != null)
        {
            tempsEffetRestant -= Time.deltaTime;
            if (tempsEffetRestant <= 0f)
            {
                effetActif.Retirer(this);
                effetActif = null;
            }
        }
        // la vitesse ne peut pas dépasser la limite du moment
        vitesse = Mathf.Min(vitesse, vitesseMax * multiplicateurVitesse);
    }
    public void Avancer()
    {
        sens = 1f;
        Accelerer();
        Deplacer();
    }

    public void Reculer()
    {
        sens = -1f;
        Accelerer();
        Deplacer();
    }

    //augmenter la vitesse, si il y a effet le multiplier( multiplicateurVitesse)
    private void Accelerer()
    {

        vitesse = Mathf.Min(vitesseMax * multiplicateurVitesse,
                             vitesse + tauxAcceleration * Time.deltaTime);
    }

    // dimunuer la vitesse.
    public void Freiner()
    {
        vitesse = Mathf.Max(0f, vitesse - tauxFreinage * Time.deltaTime);
    }

    // le sens du deplacement sera jouer par sens = 1(Avant) ou -1(Arriere)
    private void Deplacer()
    {

        transform.Translate(Vector3.forward * sens * vitesse * Time.deltaTime, Space.Self);
    }

   public void TournerGauche()
    {

        if (vitesse <= 0f) return;

        transform.Rotate(Vector3.up * -vitesseRotation * Time.deltaTime, Space.Self
            );
    }

   public  void TournerDroite()
    {
        if (vitesse <= 0f) return;
        transform.Rotate(Vector3.up * vitesseRotation * Time.deltaTime, Space.Self);
    }

    // ralentissement sans arret brusque.
    public void Decelerer()
    {
        vitesse = Mathf.Max(0f, vitesse - tauxDeceleration * Time.deltaTime);
        Deplacer();
    }


}