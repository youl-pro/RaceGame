using UnityEngine;
using TMPro;

public class AffichageVitesse : MonoBehaviour
{
    [SerializeField] private ControleVoiture controleVoiture; // Référence au contrôleur de la voiture.
    [SerializeField] private TMP_Text texteVitesse; // Référence au texte affichant la vitesse.

    // Actualise l'affichage de la vitesse à chaque frame.
    void Update()
    {
        if (controleVoiture == null || texteVitesse == null)
            return; // Arrête si une référence nécessaire est manquante.

        float vitesse = controleVoiture.Voiture.Vitesse; // Récupère la vitesse actuelle de la voiture.

        texteVitesse.text = "Vitesse : " + vitesse.ToString("F1") + " KM/H"; // Affiche la vitesse avec une décimale.
    }
}