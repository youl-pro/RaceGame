using UnityEngine;

public class ReapparitionVoiture : MonoBehaviour
{
    [SerializeField] private LayerMask masqueRoute;              // couche de la route
    [SerializeField] private float delaiHorsRoute = 2f;          // secondes hors route avant de réapparaître
    [SerializeField] private float penalite = 2f;                // secondes d'immobilisation
    [SerializeField] private float intervalleSauvegarde = 1f;    // secondes entre deux sauvegardes

    private ControleVoiture controle;
    private Rigidbody corps;

    private Vector3 positionSure;        // position où la voiture réapparaît
    private Quaternion rotationSure;
    private Vector3 positionRecente;     // position de la dernière sauvegarde
    private Quaternion rotationRecente;

    private float tempsDepuisSauvegarde;
    private float tempsHorsRoute;

    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        corps = GetComponent<Rigidbody>();

        positionSure = positionRecente = transform.position;
        rotationSure = rotationRecente = transform.rotation;
    }

    private void Update()
    {
        if (TrouverRoute(transform.position, out RaycastHit route))
        {
            tempsHorsRoute = 0f;

            // garde-fou : on remonte la voiture seulement si elle est vraiment enfoncée sous la surface
            if (transform.position.y < route.point.y - 0.3f)
            {
                transform.position = new Vector3(transform.position.x, route.point.y + 0.3f, transform.position.z);
                if (corps != null)
                    corps.linearVelocity = new Vector3(corps.linearVelocity.x, 0f, corps.linearVelocity.z);
            }

            tempsDepuisSauvegarde += Time.deltaTime;
            if (tempsDepuisSauvegarde >= intervalleSauvegarde)
            {
                positionSure = positionRecente;
                rotationSure = rotationRecente;
                positionRecente = transform.position;
                rotationRecente = transform.rotation;
                tempsDepuisSauvegarde = 0f;
            }
        }
        else
        {
            tempsHorsRoute += Time.deltaTime;
            if (tempsHorsRoute >= delaiHorsRoute)
                RemettreSurRoute();
        }
    }

    // un rayon part au-dessus de la voiture et descend : il trouve la surface de la route
    private bool TrouverRoute(Vector3 point, out RaycastHit touche)
    {
        return Physics.Raycast(point + Vector3.up * 2f, Vector3.down, out touche, 8f, masqueRoute, QueryTriggerInteraction.Ignore);
    }

    // utilisée par la sortie de route ET par la bombe
    public void RemettreSurRoute()
    {
        Vector3 position = positionSure;
        if (TrouverRoute(positionSure, out RaycastHit route))
            position.y = route.point.y + 0.5f;                  // un peu au-dessus de la route, la gravité fait le reste

        Quaternion rotation = Quaternion.Euler(0f, rotationSure.eulerAngles.y, 0f);   // voiture bien à plat
        transform.SetPositionAndRotation(position, rotation);

        if (corps != null)
        {
            corps.linearVelocity = Vector3.zero;
            corps.angularVelocity = Vector3.zero;
        }

        positionRecente = positionSure;
        rotationRecente = rotationSure;
        tempsDepuisSauvegarde = 0f;
        tempsHorsRoute = 0f;

        controle.Voiture.RecevoirEffet(new EffetPenalite(penalite));
    }
}