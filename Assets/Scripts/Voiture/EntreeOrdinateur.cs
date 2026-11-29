using UnityEngine;

/* Cette classe permet à l'ordinateur de contrôler une voiture automatiquement.
 IEntreeVoiture oblige cette classe à implémenter la méthode Lire()*/

public class EntreeOrdinateur : MonoBehaviour, IEntreeVoiture
{
    /* Référence vers le parcours de l'ordinateur.
     Les enfants de cet objet représentent les repères que la voiture doit suivre.*/
    [SerializeField] private Transform parcours;

    /* Distance à partir de laquelle la voiture considère qu'elle a atteint un repère
     et qu'elle peut passer au repère suivant.*/
    [SerializeField] private float distanceValidation = 6f;

    // Temps d'attente avant que l'ordinateur utilise l'objet (effet) qu'il possède.
    [SerializeField] private float delaiUtilisation = 2f;

    // Référence au contrôleur de la voiture.
    private ControleVoiture controle;

    // Création d'un objet PiloteOrdinateur qui décide comment la voiture doit conduire.
    private PiloteOrdinateur pilote = new PiloteOrdinateur();

    // Indique le numéro du repère que la voiture doit actuellement atteindre.
    private int indexRepere;

    // Compteur qui mesure le temps pendant lequel la voiture possède un objet.
    private float tempsAvecObjet;

    // Awake est appelée automatiquement par Unity lors de l'initialisation.
    private void Awake()
    {
        // Récupère le composant ControleVoiture présent sur le même GameObject.
        controle = GetComponent<ControleVoiture>();
    }

    /* Cette méthode retourne les commandes que l'ordinateur souhaite appliquer à la voiture.
     Elle respecte le contrat défini dans l'interface IEntreeVoiture.*/
    public CommandesVoiture Lire()
    {
        /* Vérifie que le parcours existe, qu'il contient des repères
           et que le contrôleur possède bien une référence vers la voiture.
         Si une condition est vraie, on retourne des commandes vides.*/

        if (parcours == null || parcours.childCount == 0 || controle.Voiture == null)
            return new CommandesVoiture();

        /* Récupère le vecteur qui indique la direction et la distance
        / entre la voiture et le repère actuellement visé.*/

        Vector3 versRepere = VersRepere(indexRepere);

        // Vérifie si la voiture est suffisamment proche du repère actuel.
        if (versRepere.magnitude < distanceValidation)
        {
            /*Passe au repère suivant.
             Le modulo (%) permet de revenir au premier repère
            lorsque le dernier repère est atteint.*/
            indexRepere = (indexRepere + 1) % parcours.childCount;

            // Calcule la nouvelle direction vers le prochain repère.
            versRepere = VersRepere(indexRepere);
        }

        // Récupère la direction vers laquelle la voiture regarde actuellement.
        Vector3 avant = transform.forward;

        // Ignore la direction verticale pour effectuer les calculs sur le plan horizontal.
        avant.y = 0f;

        /*Calcule l'angle entre la direction actuelle de la voiture
        et la direction vers le repère.
        Cet angle permet de savoir dans quelle direction tourner.*/
        float angle = Vector3.SignedAngle(avant, versRepere, Vector3.up);

        /* Demande au PiloteOrdinateur de décider des commandes à partir
         de l'angle et de la vitesse actuelle de la voiture.*/
        CommandesVoiture commandes = pilote.Decider(angle, controle.Voiture.Vitesse);

        // Vérifie si la voiture possède un objet dans sa réserve.
        if (controle.Voiture.Reserve != null)
        {
            // Ajoute le temps écoulé depuis la dernière image au compteur.
            tempsAvecObjet += Time.deltaTime;

            // Vérifie si le délai d'utilisation est atteint.
            if (tempsAvecObjet >= delaiUtilisation)
            {
                // Demande à la voiture d'utiliser l'objet qu'elle possède.
                commandes.Utiliser = true;

                // Remet le compteur à zéro après avoir demandé l'utilisation.
                tempsAvecObjet = 0f;
            }
        }
        else
        {
            // Si la voiture ne possède aucun objet, remet le compteur à zéro.
            tempsAvecObjet = 0f;
        }

        // Retourne toutes les commandes calculées par l'ordinateur.
        return commandes;
    }

    /* Cette méthode calcule le vecteur allant de la voiture vers un repère précis.
     Elle reçoit le numéro du repère à atteindre*/
    private Vector3 VersRepere(int index)
    {
        /* Récupère la position du repère et soustrait la position de la voiture.
         Le résultat représente la direction et la distance vers ce repère.*/
        Vector3 v = parcours.GetChild(index).position - transform.position;

        // Ignore la hauteur pour conserver uniquement la direction horizontale.
        v.y = 0f;

        // Retourne le vecteur calculé.
        return v;
    }
}