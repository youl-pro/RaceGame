using UnityEngine;

public class ClignotementVoiture : MonoBehaviour
{
    [SerializeField] private float intervalle = 0.1f; // Durée entre deux changements de visibilité.

    private ControleVoiture controle; // Référence au contrôleur de la voiture.
    private Renderer[] rendus; // Contient les composants qui affichent les parties visibles de la voiture.

    // Récupère le contrôleur et les composants visuels de la voiture.
    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        rendus = GetComponentsInChildren<Renderer>(); // Récupère les éléments visuels de la voiture et de ses enfants.
    }

    // Vérifie si un effet actif demande de faire clignoter la voiture.
    private void Update()
    {
        if (controle.Voiture == null) return; // Arrête si l'objet Voiture n'est pas encore initialisé.

        IEffet effet = controle.Voiture.EffetActif; // Récupère l'effet actuellement appliqué à la voiture.
        bool clignote = effet != null && effet.Clignote; // Vérifie si l'effet actif provoque un clignotement.

        bool visible = !clignote || Mathf.FloorToInt(Time.time / intervalle) % 2 == 0; // Alterne la visibilité lorsque l'effet demande un clignotement.

        foreach (Renderer r in rendus)
            r.enabled = visible; // Affiche ou masque chaque élément visuel de la voiture.
    }
}