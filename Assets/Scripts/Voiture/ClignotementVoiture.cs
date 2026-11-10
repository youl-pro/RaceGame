using UnityEngine;

public class ClignotementVoiture : MonoBehaviour
{
    [SerializeField] private float intervalle = 0.1f;   // secondes entre deux changements

    private ControleVoiture controle;
    private Renderer[] rendus;

    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        rendus = GetComponentsInChildren<Renderer>();   // toutes les parties visibles de la voiture
    }

    private void Update()
    {
        if (controle.Voiture == null) return;

        IEffet effet = controle.Voiture.EffetActif;
        bool clignote = effet != null && effet.Clignote;

        // toujours visible, sauf pendant un effet qui clignote : on alterne
        bool visible = !clignote || Mathf.FloorToInt(Time.time / intervalle) % 2 == 0;

        foreach (Renderer r in rendus)
            r.enabled = visible;
    }
}