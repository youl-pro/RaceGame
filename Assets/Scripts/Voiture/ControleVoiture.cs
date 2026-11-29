using System.Collections;
using UnityEngine;

public class ControleVoiture : MonoBehaviour
{
    private Voiture v;
    public Voiture Voiture => v;                 // lecture pour les autres classes

    private IEntreeVoiture entree;               // d'où viennent les commandes (clavier ou ordinateur)
    private Rigidbody corps;
    private AudioSource moteur;
    private bool explosionEnCours = false;       // vrai quand la voiture est touchée par la bombe

    public float vitesse = 20f;
    public float rotation = 80f;

    [SerializeField] private Projectile prefabProjectile;
    [SerializeField] private float dureeSaut = 1.2f;   // secondes avant le retour sur la route

    void Start()
    {
        v = new Voiture(gameObject.name, vitesse, rotation, 10f);
        corps = GetComponent<Rigidbody>();
        moteur = GetComponent<AudioSource>();
        ChoisirEntree();
    }

    // choisit la première source de commandes activée (clavier ou ordinateur)
    public void ChoisirEntree()
    {
        entree = null;
        foreach (MonoBehaviour m in GetComponents<MonoBehaviour>())
        {
            if (m is IEntreeVoiture e && m.enabled)
            {
                entree = e;
                break;
            }
        }
    }
    void Update()
    {
        v.MettreAJourEffets();
        ActualiserSonMoteur(); // Mise à jour du bruit moteur
        if (explosionEnCours || courseTerminee || entree == null) return;

        CommandesVoiture c = entree.Lire();
        bool avanceOuRecule = false;

        if (c.Avancer) { v.Avancer(Time.deltaTime); avanceOuRecule = true; }
        if (c.Reculer) { v.Reculer(Time.deltaTime); avanceOuRecule = true; }
        if (!avanceOuRecule) v.Decelerer(Time.deltaTime);

        if (c.Gauche) transform.Rotate(Vector3.up * v.TournerGauche(Time.deltaTime));
        if (c.Droite) transform.Rotate(Vector3.up * v.TournerDroite(Time.deltaTime));
        if (c.Frein) v.Freiner(Time.deltaTime);

        transform.Translate(Vector3.forward * v.Deplacer(Time.deltaTime));

        if (c.Utiliser) UtiliserReserve();
    }

    // ----- Bombe reçue -----
    public void SubirBombe(IEffet effet)
    {
        v.RecevoirEffet(effet);                  // immobilise et fait clignoter
        StartCoroutine(Explosion());
    }

    private IEnumerator Explosion()
    {
        explosionEnCours = true;                 // plus de commandes pendant l'explosion
        if (corps != null)
            corps.AddForce(Vector3.up * 8f, ForceMode.VelocityChange);   // la voiture saute
        yield return new WaitForSeconds(dureeSaut);

        ReapparitionVoiture retour = GetComponent<ReapparitionVoiture>();
        if (retour != null)
            retour.RemettreSurRoute();           // retour sur la route, vitesse nulle, clignote

        explosionEnCours = false;                // les commandes reviennent
    }

    // ----- Objet gardé -----
    private void UtiliserReserve()
    {
        IEffet effet = v.PrendreReserve();
        if (effet == null) return;               // rien à utiliser

        if (effet.VisseAdversaire)
            LancerProjectile(effet);             // la bombe part vers l'adversaire
        else
            v.RecevoirEffet(effet);              // le boost s'applique sur soi
    }

    private void LancerProjectile(IEffet effet)
    {
        ControleVoiture adversaire = TrouverAdversaire();
        if (adversaire == null) return;

        Vector3 depart = transform.position + transform.forward * 2f + Vector3.up * 0.5f;
        Projectile p = Instantiate(prefabProjectile, depart, transform.rotation);
        p.Lancer(effet, adversaire.transform, this);
    }

    private ControleVoiture TrouverAdversaire()
    {
        foreach (ControleVoiture c in FindObjectsByType<ControleVoiture>(FindObjectsSortMode.None))
        {
            if (c != this) return c;
        }
        return null;
    }

    private bool courseTerminee = false;

    public void ArreterVoiture()      // appelée par GestionnaireCourse à la fin
    {
        courseTerminee = true;
    }


    // controle son moteur

    private void ActualiserSonMoteur()
    {
        if (moteur == null || v == null) return;

        if (courseTerminee)
        {
            moteur.Stop();
            return;
        }

        float vitesseActuelle = v.Vitesse;

        if (vitesseActuelle > 0.1f)
        {
            if (!moteur.isPlaying)
                moteur.Play();

            float ratio = Mathf.Clamp01(vitesseActuelle / vitesse);
            moteur.pitch = Mathf.Lerp(0.8f, 1.5f, ratio);
        }
        else if (moteur.isPlaying)
        {
            moteur.Stop();
        }
    }

}