using System.Collections.Generic;
using System.IO;
using System.Text;
using TMPro;
using UnityEngine;

public class EcranHonneur : MonoBehaviour
{
    [SerializeField] private GameObject panneau;      // PanneauHonneur
    [SerializeField] private TMP_Text texteHonneur;

    private GestionnaireSauvegarde sauvegarde;

    private void Start()
    {
        string chemin = Path.Combine(Application.persistentDataPath, "historique.json");
        sauvegarde = new GestionnaireSauvegarde(chemin);
        panneau.SetActive(false);                     // caché au départ
    }

    public void Ouvrir()
    {
        HistoriqueParties historique = sauvegarde.Charger();
        List<PartieTerminee> meilleures = historique.Meilleures(10);   // les 10 meilleurs temps

        StringBuilder texte = new StringBuilder("Tableau d'honneur\n\n");

        if (meilleures.Count == 0)
            texte.Append("Aucune partie enregistrée.");

        for (int i = 0; i < meilleures.Count; i++)
        {
            PartieTerminee p = meilleures[i];
            texte.AppendLine((i + 1) + ". " + p.gagnant + " - " + p.temps.ToString("0.00")
                             + " s - " + p.mode + " - " + p.date);
        }

        texteHonneur.text = texte.ToString();
        panneau.SetActive(true);
    }

    public void Fermer()
    {
        panneau.SetActive(false);
    }
}
