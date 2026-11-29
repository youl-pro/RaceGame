using UnityEngine;

public class ReapparitionVoiture : MonoBehaviour
{
    [SerializeField] private LayerMask masqueRoute;              // couche de la route
    [SerializeField] private float delaiHorsRoute = 2f;          // secondes hors route avant de réapparaître
    [SerializeField] private float penalite = 2f;                // secondes d'immobilisation
    [SerializeField] private float intervalleSauvegarde = 1f;    // secondes entre deux sauvegardes

    private ControleVoiture controle;
    private Rigidbody corps;

    private Vector3 positionSure;        // position d'il y a 1 à 2 secondes (celle où on réapparaît)
    private Quaternion rotationSure;
    private Vector3 positionRecente;     // position de la dernière sauvegarde
    private Quaternion rotationRecente;

    private float tempsDepuisSauvegarde;
    private float tempsHorsRoute;
    private bool etaitSurRoute = true;                           // pour le message de test

    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        corps = GetComponent<Rigidbody>();

        positionSure = positionRecente = transform.position;
        rotationSure = rotationRecente = transform.rotation;
    }

    private void Update()
    {
        bool surRoute = SurLaRoute();

        if (surRoute != etaitSurRoute)                           // message de test, à retirer plus tard
        {
            Debug.Log(name + (surRoute ? " : sur la route" : " : hors de la route"));
            etaitSurRoute = surRoute;
        }

        if (surRoute)
        {
            tempsHorsRoute = 0f;
            tempsDepuisSauvegarde += Time.deltaTime;

            if (tempsDepuisSauvegarde >= intervalleSauvegarde)
            {
                positionSure = positionRecente;                  // la sauvegarde précédente devient la sûre
                rotationSure = rotationRecente;
                positionRecente = transform.position;            // et on sauvegarde la position actuelle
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

    private bool SurLaRoute()
    {
        return Physics.Raycast(transform.position + Vector3.up, Vector3.down, 3f, masqueRoute);
    }

    // utilisée par la sortie de route ET par la bombe
    public void RemettreSurRoute()
    {
        transform.SetPositionAndRotation(positionSure + Vector3.up * 0.5f, rotationSure);

        if (corps != null)                                       // annule la vitesse de chute
        {
            corps.linearVelocity = Vector3.zero;
            corps.angularVelocity = Vector3.zero;
        }

        positionRecente = positionSure;                          // repart de cette position
        rotationRecente = rotationSure;
        tempsDepuisSauvegarde = 0f;
        tempsHorsRoute = 0f;

        controle.Voiture.RecevoirEffet(new EffetPenalite(penalite));   // vitesse nulle + clignote
    }
}