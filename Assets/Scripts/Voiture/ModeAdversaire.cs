using UnityEngine;

public class ModeAdversaire : MonoBehaviour
{
    [SerializeField] private EntreeClavier clavier; // Référence au composant qui reçoit les commandes du clavier.
    [SerializeField] private EntreeOrdinateur ordinateur; // Référence au composant qui génère les commandes de l'ordinateur.

    private ControleVoiture controle; // Référence au contrôleur de la voiture.

    // Initialise le contrôleur et s'abonne aux changements de mode de jeu.
    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        GestionnaireJeu.Instance.ModeChoisi += Appliquer;
        Appliquer(GestionnaireJeu.Instance.Mode);
    }

    // Active ou désactive les sources de commandes selon le mode de jeu choisi.
    private void Appliquer(ModeJeu mode)
    {
        bool solo = mode == ModeJeu.SoloOrdinateur; // Vérifie si le mode solo contre l'ordinateur est sélectionné.
        ordinateur.enabled = solo; // Active les commandes de l'ordinateur si le mode solo est choisi.
        clavier.enabled = !solo; // Active les commandes du clavier lorsque le mode solo n'est pas choisi.
        controle.ChoisirEntree(); // Met à jour la source de commandes utilisée par le contrôleur.
    }

    // Se désabonne de l'événement pour éviter de conserver une référence inutile.
    private void OnDestroy()
    {
        if (GestionnaireJeu.Instance != null)
            GestionnaireJeu.Instance.ModeChoisi -= Appliquer;
    }
}