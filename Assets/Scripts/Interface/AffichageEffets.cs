using TMPro;
using UnityEngine;

public class AffichageEffets : MonoBehaviour
{
    [SerializeField] private ControleVoiture controleVoiture;   // la voiture de ce joueur
    [SerializeField] private TMP_Text texteReserve;             // objet gardé en réserve
    [SerializeField] private TMP_Text texteEffet;               // effet en cours

    private void Update()
    {
        if (controleVoiture == null || controleVoiture.Voiture == null) return;
        if (texteReserve == null || texteEffet == null) return;

        Voiture v = controleVoiture.Voiture;

        texteReserve.text = v.Reserve != null ? "Effet : " + v.Reserve.Nom : "Effet reçu : aucun";

        IEffet actif = v.EffetActif;
        texteEffet.text = actif != null
            ? actif.Nom + " : " + v.TempsEffetRestant.ToString("0.0") + " s"
            : "";
    }
}