using UnityEngine; // Permet d'utiliser les fonctionnalités principales de Unity comme GameObject et Time.
using UnityEngine.UI; // Permet de manipuler les éléments de l'interface utilisateur comme les boutons.

public class EcranDebut : MonoBehaviour
{
    [SerializeField] private GameObject panneau; // Référence vers le panneau du menu de démarrage à afficher ou masquer.
    [SerializeField] private Button boutonDeuxJoueurs; // Référence vers le bouton permettant de choisir le mode deux joueurs.
    [SerializeField] private Button boutonOrdinateur; // Référence vers le bouton permettant de jouer contre l'ordinateur.

    private void Start() // Initialise le menu lorsque le jeu démarre.
    {
        panneau.SetActive(true); // Affiche le panneau du menu de démarrage.
        Time.timeScale = 0f; // Met le jeu en pause en arrêtant l'écoulement du temps.
        GestionnaireJeu.Instance.ChangerEtat(EtatJeu.Menu); // Indique au gestionnaire que le jeu est actuellement dans l'état Menu.

        boutonDeuxJoueurs.onClick.AddListener(ChoisirDeuxJoueurs); // Associe la méthode ChoisirDeuxJoueurs au clic sur le premier bouton.
        boutonOrdinateur.onClick.AddListener(ChoisirOrdinateur); // Associe la méthode ChoisirOrdinateur au clic sur le deuxième bouton.
    }

    private void ChoisirDeuxJoueurs() // Appelée lorsque le joueur choisit le mode deux joueurs.
    {
        Choisir(ModeJeu.DeuxJoueurs); // Transmet le mode deux joueurs à la méthode commune de sélection.
    }

    private void ChoisirOrdinateur() // Appelée lorsque le joueur choisit de jouer contre l'ordinateur.
    {
        Choisir(ModeJeu.SoloOrdinateur); // Transmet le mode contre l'ordinateur à la méthode commune de sélection.
    }

    private void Choisir(ModeJeu mode) // Centralise les opérations nécessaires après le choix d'un mode de jeu.
    {
        GestionnaireJeu.Instance.ChoisirMode(mode); // Enregistre le mode de jeu choisi dans le gestionnaire.
        GestionnaireJeu.Instance.ChangerEtat(EtatJeu.EnCourse); // Change l'état du jeu pour indiquer que la course commence.
        panneau.SetActive(false); // Masque le panneau du menu de démarrage.
        Time.timeScale = 1f; // Relance l'écoulement du temps pour démarrer la course.
    }
}