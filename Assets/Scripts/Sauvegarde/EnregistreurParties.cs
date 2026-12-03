using System; // Permet d'utiliser DateTime pour récupérer la date et l'heure actuelles.
using System.IO; // Permet de construire le chemin du fichier de sauvegarde.
using UnityEngine; // Permet d'utiliser MonoBehaviour, SerializeField, Application et Debug.

public class EnregistreurParties : MonoBehaviour
{
    [SerializeField] private GestionnaireCourse course; // Référence vers le gestionnaire qui détecte la fin de la course.

    private GestionnaireSauvegarde sauvegarde; // Stocke l'objet responsable de la lecture et de l'écriture du fichier JSON.

    private void Start() // Initialise le système de sauvegarde au démarrage du GameObject.
    {
        string chemin = Path.Combine(Application.persistentDataPath, "historique.json"); // Construit le chemin du fichier JSON dans le dossier persistant de Unity.

        sauvegarde = new GestionnaireSauvegarde(chemin); // Crée le gestionnaire de sauvegarde en lui transmettant le chemin du fichier.

        course.CourseTerminee += Enregistrer; // S'abonne à l'événement CourseTerminee pour enregistrer automatiquement les résultats à la fin de la course.
    }

    private void Enregistrer(string gagnant, float temps) // Exécute l'enregistrement lorsqu'une course se termine et reçoit le gagnant ainsi que le temps.
    {
        PartieTerminee partie = new PartieTerminee // Crée un nouvel objet contenant les informations de la course terminée.
        {
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"), // Récupère la date et l'heure actuelles sous forme de texte.
            mode = GestionnaireJeu.Instance.Mode == ModeJeu.SoloOrdinateur ? "Contre l'ordinateur" : "2 joueurs", // Détermine le mode de jeu utilisé avec l'opérateur ternaire.
            gagnant = gagnant, // Affecte le nom du gagnant à la nouvelle partie.
            temps = temps // Affecte la durée de la course à la nouvelle partie.
        };

        HistoriqueParties historique = sauvegarde.Charger(); // Charge l'historique existant depuis le fichier JSON.

        historique.Ajouter(partie); // Ajoute la nouvelle partie à la liste des résultats.

        sauvegarde.Sauvegarder(historique); // Enregistre l'historique mis à jour dans le fichier JSON.
    }

    private void OnDestroy() // Appelée lorsque le GameObject est détruit ou que ce composant est supprimé.
    {
        if (course != null) course.CourseTerminee -= Enregistrer; // Se désabonne de l'événement pour éviter de conserver une référence inutile.
    }
}