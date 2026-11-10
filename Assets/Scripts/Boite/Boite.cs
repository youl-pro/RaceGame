using System.Collections;
using UnityEngine;

public class Boite : MonoBehaviour
{
    [SerializeField] private float delaiReapparition = 5f;   // secondes avant le retour de la boîte

    private Renderer rendu;
    private Collider zone;

    private void Awake()
    {
        rendu = GetComponentInChildren<Renderer>();
        zone = GetComponent<Collider>();
    }

    private bool disponible = true;
    private void OnTriggerEnter(Collider autre)
    {
        if (!disponible) return;
        ControleVoiture collecteur = autre.GetComponentInParent<ControleVoiture>();
        if (collecteur == null) return;

        disponible = false;

        IEffet effet = FabriqueEffets.CreerAleatoire();

        if (effet.EstStockable)
            collecteur.Voiture.Stocker(effet);             // le joueur décide quand l'utiliser
        else
            collecteur.Voiture.RecevoirEffet(effet);       // effet immédiat (ralentisseur)

        Debug.Log($"{collecteur.name} a reçu : {effet.GetType().Name}");   // test, à retirer plus tard
        StartCoroutine(Reapparaitre());
    }
    private IEnumerator Reapparaitre()
    {
        Afficher(false);
        yield return new WaitForSeconds(delaiReapparition);
        Afficher(true);
        disponible = true;
    }

    private void Afficher(bool visible)
    {
        rendu.enabled = visible;
        zone.enabled = visible;
    }

  
}