using UnityEngine;

public class Projectile : MonoBehaviour
{
    [SerializeField] private float vitesse = 35f;        // plus rapide qu'une voiture (20)
    [SerializeField] private float rotationMax = 60f;    // degrés par seconde : suivi limité, donc esquivable
    [SerializeField] private float dureeVie = 5f;        // disparaît si elle rate

    private IEffet effet;
    private Transform cible;
    private ControleVoiture lanceur;

    public void Lancer(IEffet effet, Transform cible, ControleVoiture lanceur)
    {
        this.effet = effet;
        this.cible = cible;
        this.lanceur = lanceur;
        Destroy(gameObject, dureeVie);
    }

    private void Update()
    {
        if (cible != null)
        {
            Vector3 versCible = cible.position - transform.position;
            versCible.y = 0f;   // la direction reste à plat
            if (versCible.sqrMagnitude > 0.001f)
            {
                Vector3 direction = Vector3.RotateTowards(transform.forward, versCible.normalized,
                                        rotationMax * Mathf.Deg2Rad * Time.deltaTime, 0f);
                transform.rotation = Quaternion.LookRotation(direction);
            }

            // suit la hauteur de la cible (côtes et descentes)
            Vector3 pos = transform.position;
            pos.y = Mathf.MoveTowards(pos.y, cible.position.y + 0.5f, vitesse * Time.deltaTime);
            transform.position = pos;
        }

        transform.Translate(Vector3.forward * vitesse * Time.deltaTime, Space.Self);   // <-- avance
    }

    private void OnTriggerEnter(Collider autre)
    {
        if (effet == null) return;   // projectile qui n'a pas été lancé par une voiture
        ControleVoiture victime = autre.GetComponentInParent<ControleVoiture>();
        if (victime == null || victime == lanceur) return;   // ignore le lanceur

        victime.SubirBombe(effet);   // saut, retour sur la route, clignotement  
        Destroy(gameObject);
    }
}
