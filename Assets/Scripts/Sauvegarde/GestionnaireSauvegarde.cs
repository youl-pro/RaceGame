using System.IO;
using UnityEngine;

public class GestionnaireSauvegarde
{
    private string chemin;

    public GestionnaireSauvegarde(string chemin)   // le chemin est donné de l'extérieur : plus facile à tester
    {
        this.chemin = chemin;
    }

    public HistoriqueParties Charger()
    {
        if (!File.Exists(chemin)) return new HistoriqueParties();

        HistoriqueParties historique = JsonUtility.FromJson<HistoriqueParties>(File.ReadAllText(chemin));
        return historique ?? new HistoriqueParties();
    }

    public void Sauvegarder(HistoriqueParties historique)
    {
        File.WriteAllText(chemin, JsonUtility.ToJson(historique, true));
    }
}