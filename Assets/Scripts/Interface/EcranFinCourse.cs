using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class EcranFinCourse : MonoBehaviour
{
    [SerializeField] private GestionnaireCourse course;   // la course à écouter
    [SerializeField] private GameObject panneau;          // PanneauFin
    [SerializeField] private TMP_Text texteResultat;

    private void Start()
    {
        panneau.SetActive(false);                // caché pendant la course
        course.CourseTerminee += Afficher;       // patron Observer : on écoute la fin de course
    }

    private void Afficher(string gagnant, float temps)
    {
        texteResultat.text = gagnant + " gagne !\nTemps : " + temps.ToString("0.00") + " s";
        panneau.SetActive(true);
        Time.timeScale = 0f;                     // fige le jeu
    }

    public void Rejouer()
    {
        Time.timeScale = 1f;                     // remet le temps en marche
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
        if (course != null) course.CourseTerminee -= Afficher;
    }
}