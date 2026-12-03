using System.IO; // Permet de manipuler les fichiers sur le disque (lecture et écriture).
using UnityEngine; // Permet d'utiliser les fonctionnalités Unity, notamment JsonUtility.

public class GestionnaireSauvegarde
{
    private string chemin; // Stocke le chemin du fichier dans lequel l'historique sera sauvegardé.

    public GestionnaireSauvegarde(string chemin) // Reçoit le chemin du fichier depuis l'extérieur pour faciliter les tests.
    {
        this.chemin = chemin; // Affecte le chemin reçu à l'attribut de la classe.
    }

    public HistoriqueParties Charger() // Charge l'historique des parties depuis le fichier JSON.
    {
        if (!File.Exists(chemin)) return new HistoriqueParties(); // Vérifie si le fichier existe, sinon retourne un historique vide.

        HistoriqueParties historique = JsonUtility.FromJson<HistoriqueParties>(File.ReadAllText(chemin)); // Lit le fichier JSON et convertit son contenu en objet HistoriqueParties.

        return historique ?? new HistoriqueParties(); // Retourne l'historique chargé ou crée un historique vide si le résultat est null.
    }

    public void Sauvegarder(HistoriqueParties historique) // Sauvegarde l'historique reçu dans le fichier JSON.
    {
        File.WriteAllText(chemin, JsonUtility.ToJson(historique, true)); // Convertit l'historique en JSON formaté puis écrit le résultat dans le fichier.
    }
}