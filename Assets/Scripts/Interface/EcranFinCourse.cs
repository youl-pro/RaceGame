using TMPro; // Permet d'utiliser les éléments de texte TextMeshPro dans l'interface Unity.
using UnityEngine; // Permet d'utiliser les fonctionnalités principales de Unity.
using UnityEngine.SceneManagement; // Permet de gérer le chargement et le changement de scènes.

public class EcranFinCourse : MonoBehaviour
{
    [SerializeField] private GestionnaireCourse course; // Référence vers le gestionnaire de course qui déclenche l'événement de fin.
    [SerializeField] private GameObject panneau; // Référence vers le panneau affichant le résultat de la course.
    [SerializeField] private TMP_Text texteResultat; // Référence vers le texte qui affiche le gagnant et son temps.

    private void Start() // Initialise l'écran de fin lorsque le composant démarre.
    {
        panneau.SetActive(false); // Masque le panneau de fin pendant le déroulement de la course.
        course.CourseTerminee += Afficher; // S'abonne à l'événement CourseTerminee pour afficher automatiquement le résultat.
    }

    private void Afficher(string gagnant, float temps) // Reçoit le nom du gagnant et la durée de la course lorsque celle-ci se termine.
    {
        texteResultat.text = gagnant + " gagne !\nTemps : " + temps.ToString("0.00") + " s"; // Affiche le gagnant et son temps avec deux décimales.
        panneau.SetActive(true); // Affiche le panneau de fin de course.
        Time.timeScale = 0f; // Met le jeu en pause en arrêtant l'écoulement du temps.
    }

    public void Rejouer() // Permet de recommencer la course lorsque le joueur clique sur le bouton Rejouer.
    {
        Time.timeScale = 1f; // Rétablit l'écoulement normal du temps avant de recharger la scène.
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // Recharge la scène actuellement utilisée pour recommencer la partie.
    }

    private void OnDestroy() // Appelée lorsque le GameObject est détruit ou que ce composant est supprimé.
    {
        Time.timeScale = 1f; // Rétablit le temps normal pour éviter de laisser le jeu en pause.
        if (course != null) course.CourseTerminee -= Afficher; // Se désabonne de l'événement pour éviter de conserver une référence inutile.
    }
}