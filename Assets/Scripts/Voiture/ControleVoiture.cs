using System.Collections;
using UnityEngine;

public class ControleVoiture : MonoBehaviour
{
    private Voiture v; // Contient la logique métier et les caractéristiques de la voiture.
    public Voiture Voiture => v; // Permet aux autres classes d'accéder à l'objet Voiture.

    private IEntreeVoiture entree; // Définit la source des commandes (clavier ou ordinateur).
    private Rigidbody corps; // Référence au composant physique de la voiture.
    private AudioSource moteur; // Référence au composant qui joue le son du moteur.
    private bool explosionEnCours = false; // Indique si la voiture est en train de subir une explosion.

    public float vitesse = 20f; // Définit la vitesse maximale de la voiture.
    public float rotation = 80f; // Définit la vitesse de rotation de la voiture.

    [SerializeField] private Projectile prefabProjectile; // Référence au projectile utilisé pour lancer un effet.
    [SerializeField] private float dureeSaut = 1.2f; // Durée du saut provoqué par une bombe.

    // Initialise la voiture et récupère les composants nécessaires.
    void Start()
    {
        v = new Voiture(gameObject.name, vitesse, rotation, 10f); // Crée l'objet Voiture avec ses caractéristiques.
        corps = GetComponent<Rigidbody>(); // Récupère le composant physique.
        if (corps != null)
            corps.constraints = RigidbodyConstraints.FreezeRotation;   // la physique ne fait plus pivoter la voiture
        moteur = GetComponent<AudioSource>(); // Récupère le composant audio.
        ChoisirEntree(); // Sélectionne la source de commandes active.
    }

    // Choisit la première source de commandes activée parmi les composants du GameObject.
    public void ChoisirEntree()
    {
        entree = null; // Réinitialise la source de commandes.
        foreach (MonoBehaviour m in GetComponents<MonoBehaviour>())
        {
            if (m is IEntreeVoiture e && m.enabled) // Vérifie si le composant implémente l'interface et est activé.
            {
                entree = e; // Affecte la source de commandes trouvée.
                break; // Arrête la recherche après avoir trouvé une source valide.
            }
        }
    }

    // Lit les commandes et gère les déplacements, les effets et les actions de la voiture à chaque frame.
    void Update()
    {
        v.MettreAJourEffets(Time.deltaTime); // Met à jour la durée des effets actifs.
        ActualiserSonMoteur(); // Actualise le son du moteur selon la vitesse.

        if (explosionEnCours || courseTerminee || entree == null) return; // Ignore les commandes si la voiture ne peut pas conduire.

        CommandesVoiture c = entree.Lire(); // Récupère les commandes de la source active.
        bool avanceOuRecule = false; // Indique si la voiture reçoit une commande de déplacement.

        if (c.Avancer) { v.Avancer(Time.deltaTime); avanceOuRecule = true; } // Accélère la voiture vers l'avant.
        if (c.Reculer) { v.Reculer(Time.deltaTime); avanceOuRecule = true; } // Accélère la voiture vers l'arrière.
        if (!avanceOuRecule) v.Decelerer(Time.deltaTime); // Ralentit la voiture si aucune direction n'est demandée.

        if (c.Gauche) transform.Rotate(Vector3.up * v.TournerGauche(Time.deltaTime)); // Tourne la voiture vers la gauche.
        if (c.Droite) transform.Rotate(Vector3.up * v.TournerDroite(Time.deltaTime)); // Tourne la voiture vers la droite.
        if (c.Frein) v.Freiner(Time.deltaTime); // Diminue la vitesse en appliquant le frein.

        transform.Translate(Vector3.forward * v.Deplacer(Time.deltaTime)); // Déplace physiquement la voiture selon sa vitesse calculée.

        if (c.Utiliser) UtiliserReserve(); // Utilise l'effet conservé dans la réserve.
    }

    // ----- Bombe reçue -----

    // Applique l'effet de la bombe et déclenche l'explosion.
    public void SubirBombe(IEffet effet)
    {
        v.RecevoirEffet(effet); // Applique l'effet reçu à la voiture.
        StartCoroutine(Explosion()); // Lance la séquence de l'explosion.
    }

    // Gère le saut, l'attente et la réapparition de la voiture après une explosion.
    private IEnumerator Explosion()
    {
        explosionEnCours = true; // Bloque les commandes pendant l'explosion.

        if (corps != null)
            corps.AddForce(Vector3.up * 8f, ForceMode.VelocityChange); // Propulse la voiture vers le haut.

        yield return new WaitForSeconds(dureeSaut); // Attend la fin de la durée du saut.

        ReapparitionVoiture retour = GetComponent<ReapparitionVoiture>(); // Récupère le composant responsable de la réapparition.

        if (retour != null)
            retour.RemettreSurRoute(); // Replace la voiture sur la route et applique une pénalité.

        explosionEnCours = false; // Autorise à nouveau les commandes.
    }

    // ----- Objet gardé -----

    // Récupère et utilise l'effet conservé dans la réserve.
    private void UtiliserReserve()
    {
        IEffet effet = v.PrendreReserve(); // Récupère l'effet et vide la réserve.

        if (effet == null) return; // Arrête si aucun effet n'est disponible.

        if (effet.VisseAdversaire)
            LancerProjectile(effet); // Lance le projectile vers l'adversaire si l'effet le vise.
        else
            v.RecevoirEffet(effet); // Applique directement l'effet sur sa propre voiture.
    }

    // Crée un projectile et le lance en direction de l'adversaire.
    private void LancerProjectile(IEffet effet)
    {
        ControleVoiture adversaire = TrouverAdversaire(); // Recherche le contrôleur de la voiture adverse.

        if (adversaire == null) return; // Arrête si aucun adversaire n'est trouvé.

        Vector3 depart = transform.position + transform.forward * 2f + Vector3.up * 0.5f; // Calcule la position de départ du projectile.
        Projectile p = Instantiate(prefabProjectile, depart, transform.rotation); // Crée le projectile dans la scène.
        p.Lancer(effet, adversaire.transform, this); // Lance le projectile vers l'adversaire.
    }

    // Recherche une autre voiture dans la scène.
    private ControleVoiture TrouverAdversaire()
    {
        foreach (ControleVoiture c in FindObjectsByType<ControleVoiture>(FindObjectsSortMode.None))
        {
            if (c != this) return c; // Retourne le contrôleur de la voiture différente de celle-ci.
        }

        return null; // Retourne null si aucun adversaire n'est trouvé.
    }

    private bool courseTerminee = false; // Indique si la course est terminée.

    // Bloque les commandes de la voiture lorsque la course se termine.
    public void ArreterVoiture()
    {
        courseTerminee = true;
    }

    // ----- Contrôle du son moteur -----

    // Adapte la lecture et la hauteur du son du moteur selon la vitesse de la voiture.
    private void ActualiserSonMoteur()
    {
        if (moteur == null || v == null) return; // Vérifie que les références nécessaires existent.

        if (courseTerminee)
        {
            moteur.Stop(); // Arrête le moteur lorsque la course est terminée.
            return;
        }

        float vitesseActuelle = v.Vitesse; // Récupère la vitesse actuelle de la voiture.

        if (vitesseActuelle > 0.1f)
        {
            if (!moteur.isPlaying)
                moteur.Play(); // Démarre le son si le moteur est arrêté.

            float ratio = Mathf.Clamp01(vitesseActuelle / vitesse); // Calcule un rapport de vitesse entre 0 et 1.
            moteur.pitch = Mathf.Lerp(0.8f, 1.5f, ratio); // Modifie la hauteur du son selon la vitesse.
        }
        else if (moteur.isPlaying)
        {
            moteur.Stop(); // Arrête le son lorsque la voiture est presque immobile.
        }
    }
}