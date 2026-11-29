
using UnityEngine;
using TMPro;

public class AffichageVitesse : MonoBehaviour
{
    [SerializeField] private ControleVoiture controleVoiture;
    [SerializeField] private TMP_Text texteVitesse;

    void Update()
    {
        if (controleVoiture == null || texteVitesse == null)
            return;

        float vitesse = controleVoiture.Voiture.Vitesse;

        texteVitesse.text = "Vitesse : " + vitesse.ToString("F1") + "KM/H";
    }
}
