using UnityEngine;
using System;

public class Voiture : IDeplacable
{
    // ----- État de la voiture -----

    private string nom; // Nom de la voiture.
    private float vitesse; // Vitesse actuelle de la voiture.
    public float Vitesse => vitesse; // Permet aux autres classes de lire la vitesse.
    private float vitesseMax; // Vitesse maximale de la voiture.
    private float vitesseRotation; // Vitesse de rotation de la voiture.
    private float tauxFreinage; // Intensité du freinage.
    private float tauxAcceleration = 4f; // Vitesse à laquelle la voiture accélère.
    private float sens = 1f; // Définit le sens du déplacement : avant (1) ou arrière (-1).
    private float multiplicateurVitesse = 1f; // Modifie la vitesse selon l'effet actif.
    private float tempsEffetRestant = 0; // Temps restant avant la fin de l'effet actif.
    private float tauxDeceleration = 10f; // Vitesse à laquelle la voiture ralentit sans freiner.
    public float TempsEffetRestant => tempsEffetRestant; //temps de l'effet.

    //------ Interface pour rajouter des effets.

    private IEffet effetActif; // Représente l'effet actuellement appliqué à la voiture.
    public IEffet EffetActif => effetActif; // Permet aux autres classes de consulter l'effet actif.
    private IEffet reserve; // Stocke un effet pour une utilisation ultérieure.
    public IEffet Reserve => reserve; // Permet aux autres classes de consulter l'effet en réserve.

    // Initialise la voiture avec son nom et ses caractéristiques.
    public Voiture(string nom, float vitesseMax, float vitesseRotation, float tauxFreinage)
    {
        this.nom = nom;
        this.vitesseMax = vitesseMax;
        this.vitesse = 0f; // La voiture commence à l'arrêt.
        this.vitesseRotation = vitesseRotation;
        this.tauxFreinage = tauxFreinage;
    }

    // Calcule la nouvelle vitesse en fonction de l'accélération et du multiplicateur.
    private float CalculerAcceleration(float deltaTime)
    {
        return Math.Min(
            vitesseMax * multiplicateurVitesse,
            vitesse + tauxAcceleration * deltaTime
        );
    }

    // Fait avancer la voiture et définit le sens vers l'avant.
    public void Avancer(float deltaTime)
    {
        sens = 1f;
        vitesse = CalculerAcceleration(deltaTime);
    }

    // Fait reculer la voiture et définit le sens vers l'arrière.
    public void Reculer(float deltaTime)
    {
        sens = -1f;
        vitesse = CalculerAcceleration(deltaTime);
    }

    // Calcule la diminution progressive de la vitesse.
    private float CalculerDeceleration(float deltaTime)
    {
        return Math.Max(0f, vitesse - tauxDeceleration * deltaTime);
    }

    // Ralentit progressivement la voiture sans freinage brusque.
    public void Decelerer(float deltaTime)
    {
        vitesse = CalculerDeceleration(deltaTime);
    }

    // Calcule la diminution de vitesse provoquée par le freinage.
    private float CalculerFreinage(float deltaTime)
    {
        return Math.Max(0f, vitesse - tauxFreinage * deltaTime);
    }

    // Diminue la vitesse de la voiture en freinant.
    public void Freiner(float deltaTime)
    {
        vitesse = CalculerFreinage(deltaTime);
    }

    // Calcule la distance parcourue selon la vitesse, le temps et le sens.
    private float CalculerDeplacement(float deltaTime)
    {
        return sens * vitesse * deltaTime;
    }

    // Retourne la distance de déplacement calculée.
    public float Deplacer(float deltaTime)
    {
        return CalculerDeplacement(deltaTime);
    }

    // Calcule l'angle de rotation vers la gauche.
    private float CalculerRotationGauche(float deltaTime)
    {
        return -vitesseRotation * deltaTime;
    }

    // Retourne l'angle de rotation vers la gauche si la voiture avance.
    public float TournerGauche(float deltaTime)
    {
        if (vitesse <= 0f) return 0f;
        return CalculerRotationGauche(deltaTime);
    }

    // Calcule l'angle de rotation vers la droite.
    private float CalculerRotationDroite(float deltaTime)
    {
        return vitesseRotation * deltaTime;
    }

    // Retourne l'angle de rotation vers la droite si la voiture avance.
    public float TournerDroite(float deltaTime)
    {
        if (vitesse <= 0f) return 0f;
        return CalculerRotationDroite(deltaTime);
    }

    //---------- IEffet

    // Place un effet dans la réserve en remplaçant le précédent.
    public void Stocker(IEffet effet)
    {
        reserve = effet;
    }

    // Récupère l'effet en réserve et vide la réserve.
    public IEffet PrendreReserve()
    {
        IEffet effet = reserve;
        reserve = null;
        return effet;
    }

    // Définit le multiplicateur qui modifie la vitesse maximale.
    public void DefinirMultiplicateur(float facteur)
    {
        multiplicateurVitesse = facteur;
    }

    // Remplace l'effet actif par un nouvel effet et l'applique à la voiture.
    public void RecevoirEffet(IEffet effet)
    {
        effetActif?.Retirer(this);
        effetActif = effet;
        tempsEffetRestant = effet.Duree;
        effet.Appliquer(this);
    }

    // Met à jour la durée de l'effet et retire celui-ci lorsqu'il expire.
    public void MettreAJourEffets(float deltaTime)
    {
        if (effetActif != null)
        {
            tempsEffetRestant -= deltaTime;
            if (tempsEffetRestant <= 0f)
            {
                effetActif.Retirer(this);
                effetActif = null;
            }
        }

        // Empêche la vitesse de dépasser la limite autorisée par le multiplicateur actuel.
        vitesse = Mathf.Min(vitesse, vitesseMax * multiplicateurVitesse);
    }
}