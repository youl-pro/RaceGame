using UnityEngine;
using System;


public class Voiture: IDeplacable

{

    // ----- État de la voiture -----

    private string nom;

    private float vitesse;        // vitesse actuelle, varie dynamiquement
    public float Vitesse => vitesse; // pour acceder  à la vitesse de la voiture.
    private float vitesseMax;     // vitesse maximale atteignable
    private float vitesseRotation;
    private float tauxFreinage;
    private float tauxAcceleration = 4f; // à quelle vitesse elle accélère
    private float sens = 1f; // 1 vers avant, -1 vers l'arriere.
    private float multiplicateurVitesse = 1f; // 1 vitesse normale, 1.5 (pour Boost par exemple, elle peut faire depasser la limite de vitesse lors d'un effet)
    private float tempsEffetRestant = 0; 
    private float tauxDeceleration = 4f;   // nouveau, pour ralentir quand on relâche



    //------Interface pour rajout des effets.
    private IEffet effetActif;
    public IEffet EffetActif => effetActif;
    private IEffet reserve;
    public IEffet Reserve => reserve;
    public Voiture(string nom, float vitesseMax, float vitesseRotation, float tauxFreinage)
    { 
        this.nom = nom;
        this.vitesseMax = vitesseMax;
        this.vitesse = 0f; // commence à l'arrêt
        this.vitesseRotation = vitesseRotation;
        this.tauxFreinage = tauxFreinage;
    }





    //augmenter la vitesse, si il y a effet le multiplier( multiplicateurVitesse)
    private float CalculerAcceleration(float deltaTime)
    {
        return Math.Min(
            vitesseMax * multiplicateurVitesse,
            vitesse + tauxAcceleration * deltaTime
        );
    }
    public void Avancer(float deltaTime)
    {
        sens = 1f;
        vitesse = CalculerAcceleration(deltaTime);
    }

    public void Reculer(float deltaTime)
    {
        sens = -1f;
        vitesse = CalculerAcceleration(deltaTime);
    }

    private float CalculerDeceleration(float deltaTime)
    {
        return Math.Max(0f, vitesse - tauxDeceleration * deltaTime);

    }
    // ralentissement sans arret brusque.
    public void Decelerer(float deltaTime)
    {
        vitesse = CalculerDeceleration(deltaTime);

    }

    // dimunuer la vitesse.
    private float CalculerFreinage(float deltaTime)
    {
      return   Math.Max(0f, vitesse - tauxFreinage * deltaTime);
    }

    public void Freiner(float deltaTime)
    {
        vitesse = CalculerFreinage(deltaTime);
    }


    /* le sens du deplacement sera jouer par sens = 1(Avant) ou -1(Arriere)
       Notre fonction sera private car elle sera seulement utiliser dans la classe voiture.*/
    private float CalculerDeplacement(float deltaTime)
    {
        return sens * vitesse * deltaTime;

    }

    public float Deplacer(float deltaTime)
    {
        return CalculerDeplacement(deltaTime);
    }



    // Calcule l'angle de rotation vers la gauche.
    private float CalculerRotationGauche(float deltaTime)
    {
        return -vitesseRotation * deltaTime;
    }

    // Retourne l'angle calculé.
    public float TournerGauche(float deltaTime)
    {
        if (vitesse <= 0f) return 0f;
        return  CalculerRotationGauche(deltaTime);
    }


    // Calcule l'angle de rotation vers la droite.
    private float CalculerRotationDroite(float deltaTime)
    {
        return vitesseRotation * deltaTime;
    }

    // Retourne l'angle calculé.
    public float TournerDroite(float deltaTime)
    {
        if (vitesse <= 0f) return 0f;

        return CalculerRotationDroite(deltaTime);
    }






    //----------IEffet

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

}