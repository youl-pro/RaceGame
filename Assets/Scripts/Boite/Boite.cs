using System.Collections; // Permet d'utiliser les coroutines IEnumerator.
using UnityEngine; // Permet d'utiliser les fonctionnalités de Unity.

public class Boite : MonoBehaviour // Classe qui représente une boîte que les voitures peuvent récupérer pendant la course.
{
    [SerializeField] private float delaiReapparition = 5f; // Définit le délai en secondes avant que la boîte réapparaisse.

    private Renderer rendu; // Référence au composant Renderer responsable de l'affichage visuel de la boîte.

    private Collider zone; // Référence au Collider qui détecte les voitures entrant dans la boîte.

    private void Awake() // Méthode Unity appelée lors de l'initialisation de l'objet.
    {
        rendu = GetComponentInChildren<Renderer>(); // Récupère le Renderer de cet objet ou de l'un de ses enfants.

        zone = GetComponent<Collider>(); // Récupère le Collider attaché directement à cet objet.
    }

    private bool disponible = true; // Indique si la boîte peut être récupérée par une voiture.

    private void OnTriggerEnter(Collider autre) // Méthode appelée lorsqu'un objet entre dans la zone de détection de la boîte.
    {
        if (!disponible) return; // Empêche de récupérer la boîte si elle est déjà utilisée.

        ControleVoiture collecteur = autre.GetComponentInParent<ControleVoiture>(); // Recherche le composant ControleVoiture sur l'objet touché ou l'un de ses parents.

        if (collecteur == null) return; // Arrête la méthode si l'objet entré dans la boîte n'appartient pas à une voiture.

        disponible = false; // Rend immédiatement la boîte indisponible pour éviter plusieurs récupérations.

        IEffet effet = FabriqueEffets.CreerAleatoire(); // Demande à la fabrique de créer un effet choisi aléatoirement.

        if (effet.EstStockable) // Vérifie si l'effet peut être conservé en réserve par le joueur.
            collecteur.Voiture.Stocker(effet); // Stocke l'effet dans la voiture pour que le joueur puisse l'utiliser plus tard.
        else // Exécute ce bloc si l'effet ne peut pas être stocké.
            collecteur.Voiture.RecevoirEffet(effet); // Applique immédiatement l'effet à la voiture.

        StartCoroutine(Reapparaitre()); // Lance la coroutine responsable de faire disparaître puis réapparaître la boîte.
    }

    private IEnumerator Reapparaitre() // Coroutine qui gère la disparition temporaire et la réapparition de la boîte.
    {
        Afficher(false); // Cache visuellement la boîte et désactive sa zone de détection.

        yield return new WaitForSeconds(delaiReapparition); // Attend le nombre de secondes défini avant de continuer l'exécution.

        Afficher(true); // Réaffiche la boîte et réactive sa zone de détection.

        disponible = true; // Autorise à nouveau les voitures à récupérer la boîte.
    }

    // Méthode responsable de rendre la boîte visible ou invisible.
    private void Afficher(bool visible)
    {
        rendu.enabled = visible; // Active ou désactive l'affichage visuel de la boîte.

        zone.enabled = visible; // Active ou désactive la détection des collisions de la boîte.
    }
}