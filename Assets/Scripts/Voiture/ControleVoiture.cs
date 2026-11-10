using UnityEngine;
using UnityEngine.InputSystem;

public class ControleVoiture : MonoBehaviour
{
    private Voiture v;
    public Voiture Voiture => v;

    public float vitesse = 20f;
    public float rotation = 80f;

    public Key toucheAvancer = Key.W;
    public Key toucheReculer = Key.S;
    public Key toucheGauche = Key.A;
    public Key toucheDroite = Key.D;
    public Key toucheZero = Key.C;
    public Key toucheUtiliser = Key.Space;   // utilise l'objet gardé (Key.Enter pour le joueur 2)

    [SerializeField] private Projectile prefabProjectile;

    void Start()
    {
        v = new Voiture(gameObject.name, vitesse, rotation, 10f, transform);
    }

    void Update()
    {
        v.MettreAJourEffets();

        bool avanceOuRecule = false;

        if (Keyboard.current[toucheAvancer].isPressed)
        {
            v.Avancer();
            avanceOuRecule = true;
        }

        if (Keyboard.current[toucheReculer].isPressed)
        {
            v.Reculer();
            avanceOuRecule = true;
        }

        if (!avanceOuRecule)
            v.Decelerer();

        if (Keyboard.current[toucheGauche].isPressed)
            v.TournerGauche();

        if (Keyboard.current[toucheDroite].isPressed)
            v.TournerDroite();

        if (Keyboard.current[toucheZero].isPressed)
            v.Freiner();

        if (Keyboard.current[toucheUtiliser].wasPressedThisFrame)
            UtiliserReserve();
    }

    private void UtiliserReserve()
    {
        IEffet effet = v.PrendreReserve();
        if (effet == null) return;                // rien à utiliser

        if (effet.VisseAdversaire)
            LancerProjectile(effet);              // la bombe part vers l'adversaire
        else
            v.RecevoirEffet(effet);               // le boost s'applique sur soi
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
}