using System.Collections.Generic; // Permet d'utiliser les listes génériques List<T>.
using System.IO;                  // Permet de manipuler les chemins et les fichiers.
using System.Text;                // Permet de construire du texte efficacement avec StringBuilder.
using TMPro;                      // Permet d'utiliser les textes TextMeshPro.
using UnityEngine;                // Donne accès aux fonctionnalités de Unity.

public class EcranHonneur : MonoBehaviour
{
    [SerializeField] private GameObject panneau; // Référence au panneau du tableau d'honneur.
    [SerializeField] private TMP_Text texteHonneur; // Référence au texte qui affiche les résultats.

    private GestionnaireSauvegarde sauvegarde; // Objet responsable de charger l'historique JSON.

    private void Start()
    {
        // Construit le chemin du fichier historique.json dans le dossier persistant de l'application.
        string chemin = Path.Combine(Application.persistentDataPath, "historique.json");

        // Crée le gestionnaire qui permettra de lire l'historique des parties.
        sauvegarde = new GestionnaireSauvegarde(chemin);

        panneau.SetActive(false); // Cache le panneau au démarrage du jeu.
    }

    public void Ouvrir()
    {
        // Charge l'historique des parties enregistrées dans le fichier JSON.
        HistoriqueParties historique = sauvegarde.Charger();

        // Récupère les 10 parties ayant les temps les plus courts.
        List<PartieTerminee> meilleures = historique.Meilleures(10);

        // Prépare le texte qui sera affiché dans le tableau d'honneur.
        StringBuilder texte = new StringBuilder("Tableau d'honneur\n\n");

        // Vérifie si aucune partie n'a encore été enregistrée.
        if (meilleures.Count == 0)
            texte.Append("Aucune partie enregistrée.");

        // Parcourt toutes les parties retenues dans le classement.
        for (int i = 0; i < meilleures.Count; i++)
        {
            // Récupère la partie correspondant à la position actuelle.
            PartieTerminee p = meilleures[i];

            // Ajoute le rang, le gagnant, le temps, le mode et la date au texte.
            texte.AppendLine((i + 1) + ". " + p.gagnant + " - " + p.temps.ToString("0.00")
                             + " s - " + p.mode + " - " + p.date);
        }

        // Transfère le texte construit vers le composant TextMeshPro.
        texteHonneur.text = texte.ToString();

        // Affiche le panneau du tableau d'honneur.
        panneau.SetActive(true);
    }

    public void Fermer()
    {
        // Cache le panneau du tableau d'honneur.
        panneau.SetActive(false);
    }
}