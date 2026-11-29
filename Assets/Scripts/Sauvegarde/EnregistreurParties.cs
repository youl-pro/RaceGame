using System;
using System.IO;
using UnityEngine;

public class EnregistreurParties : MonoBehaviour
{
    [SerializeField] private GestionnaireCourse course;

    private GestionnaireSauvegarde sauvegarde;

    private void Start()
    {
        string chemin = Path.Combine(Application.persistentDataPath, "historique.json");
        sauvegarde = new GestionnaireSauvegarde(chemin);
        course.CourseTerminee += Enregistrer;          // patron Observer : on écoute la fin de course
    }

    private void Enregistrer(string gagnant, float temps)
    {
        PartieTerminee partie = new PartieTerminee
        {
            date = DateTime.Now.ToString("yyyy-MM-dd HH:mm"),
            mode = GestionnaireJeu.Instance.Mode == ModeJeu.SoloOrdinateur ? "Contre l'ordinateur" : "2 joueurs",
            gagnant = gagnant,
            temps = temps
        };

        HistoriqueParties historique = sauvegarde.Charger();
        historique.Ajouter(partie);
        sauvegarde.Sauvegarder(historique);

        Debug.Log("Partie enregistrée : " + gagnant + " en " + temps.ToString("0.00") + " s");
    }

    private void OnDestroy()
    {
        if (course != null) course.CourseTerminee -= Enregistrer;
    }
}
