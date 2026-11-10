using UnityEngine;

public class ReapparitionVoiture : MonoBehaviour
{
    [SerializeField] private LayerMask masqueRoute;          // couche de la route
    [SerializeField] private float delaiHorsRoute = 2f;      // secondes hors route avant de réapparaître
    [SerializeField] private float penalite = 2f;            // secondes d'immobilisation

    private ControleVoiture controle;
    private Rigidbody corps;
    private Vector3 dernierePosition;
    private Quaternion derniereRotation;
    private float tempsHorsRoute;

    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        corps = GetComponent<Rigidbody>();
        dernierePosition = transform.position;
        derniereRotation = transform.rotation;
    }

    private void Update()
    {
        if (SurLaRoute())
        {
            tempsHorsRoute = 0f;
            dernierePosition = transform.position;
            derniereRotation = transform.rotation;
        }
        else
        {
            tempsHorsRoute += Time.deltaTime;
            if (tempsHorsRoute >= delaiHorsRoute)
                Reapparaitre();
        }
    }

    // un rayon part un peu au-dessus de la voiture et descend : touche-t-il la route ?
    private bool SurLaRoute()
    {
        return Physics.Raycast(transform.position + Vector3.up, Vector3.down, 3f, masqueRoute);
    }

    private void Reapparaitre()
    {
        transform.SetPositionAndRotation(dernierePosition + Vector3.up * 0.5f, derniereRotation);

        if (corps != null)   // annule la vitesse de chute accumulée
        {
            corps.linearVelocity = Vector3.zero;
            corps.angularVelocity = Vector3.zero;
        }

        tempsHorsRoute = 0f;
        controle.Voiture.RecevoirEffet(new EffetPenalite(penalite));
    }
}