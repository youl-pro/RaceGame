using UnityEngine;

// Cette classe permet à l'ordinateur de contrôler une voiture automatiquement.
// Elle implémente IEntreeVoiture et doit donc fournir la méthode Lire().
public class EntreeOrdinateur : MonoBehaviour, IEntreeVoiture
{
    // Parcours contenant les repères que la voiture doit suivre.
    [SerializeField] private Transform parcours;

    // Distance à partir de laquelle la voiture passe au repère suivant.
    [SerializeField] private float distanceValidation = 6f;

    // Temps d'attente avant que l'ordinateur utilise un objet.
    [SerializeField] private float delaiUtilisation = 2f;

    // Référence vers le contrôleur de la voiture.
    private ControleVoiture controle;

    // Objet qui décide comment la voiture doit conduire.
    private PiloteOrdinateur pilote = new PiloteOrdinateur();

    // Numéro du repère que la voiture doit atteindre.
    private int indexRepere;

    // Temps écoulé depuis que la voiture possède un objet.
    private float tempsAvecObjet;

    // Awake est appelée automatiquement par Unity à l'initialisation.
    private void Awake()
    {
        // Récupère le contrôleur présent sur le même GameObject.
        controle = GetComponent<ControleVoiture>();
    }

    // Retourne les commandes que l'ordinateur souhaite appliquer à la voiture.
    public CommandesVoiture Lire()
    {
        // Vérifie que le parcours et le contrôleur sont correctement configurés.
        if (parcours == null || parcours.childCount == 0 || controle.Voiture == null)
            return new CommandesVoiture();

        // Calcule la direction et la distance vers le repère actuel.
        Vector3 versRepere = VersRepere(indexRepere);

        // Vérifie si la voiture est suffisamment proche du repère.
        if (versRepere.magnitude < distanceValidation)
        {
            // Passe au repère suivant et revient au premier après le dernier.
            indexRepere = (indexRepere + 1) % parcours.childCount;

            // Calcule la direction vers le nouveau repère.
            versRepere = VersRepere(indexRepere);
        }

        // Récupère la direction vers laquelle la voiture regarde.
        Vector3 avant = transform.forward;

        // Ignore la hauteur pour travailler uniquement sur le plan horizontal.
        avant.y = 0f;

        // Calcule l'angle entre la voiture et le repère pour déterminer le virage.
        float angle = Vector3.SignedAngle(avant, versRepere, Vector3.up);

        // Demande au pilote de calculer les commandes selon l'angle et la vitesse.
        CommandesVoiture commandes = pilote.Decider(angle, controle.Voiture.Vitesse);

        // Vérifie si la voiture possède un objet dans sa réserve.
        if (controle.Voiture.Reserve != null)
        {
            // Ajoute le temps écoulé au compteur.
            tempsAvecObjet += Time.deltaTime;

            // Vérifie si le délai d'utilisation est atteint.
            if (tempsAvecObjet >= delaiUtilisation)
            {
                // Demande à la voiture d'utiliser son objet.
                commandes.Utiliser = true;

                // Réinitialise le compteur.
                tempsAvecObjet = 0f;
            }
        }
        else
        {
            // Réinitialise le compteur si aucun objet n'est disponible.
            tempsAvecObjet = 0f;
        }

        // Retourne les commandes calculées.
        return commandes;
    }

    // Calcule le vecteur entre la voiture et un repère précis.
    private Vector3 VersRepere(int index)
    {
        // Soustrait la position de la voiture à celle du repère.
        Vector3 v = parcours.GetChild(index).position - transform.position;

        // Ignore la hauteur pour conserver uniquement la direction horizontale.
        v.y = 0f;

        // Retourne le vecteur calculé.
        return v;
    }
}