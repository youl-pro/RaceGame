using UnityEngine;
using UnityEngine.UI;

public class EcranDebut : MonoBehaviour
{
    [SerializeField] private GameObject panneau;          // le menu à cacher après le choix
    [SerializeField] private Button boutonDeuxJoueurs;
    [SerializeField] private Button boutonOrdinateur;

    private void Start()
    {
        panneau.SetActive(true);
        Time.timeScale = 0f;                              // le jeu attend le choix du joueur
        GestionnaireJeu.Instance.ChangerEtat(EtatJeu.Menu);

        boutonDeuxJoueurs.onClick.AddListener(ChoisirDeuxJoueurs);
        boutonOrdinateur.onClick.AddListener(ChoisirOrdinateur);
    }

    private void ChoisirDeuxJoueurs() { Choisir(ModeJeu.DeuxJoueurs); }
    private void ChoisirOrdinateur() { Choisir(ModeJeu.SoloOrdinateur); }

    private void Choisir(ModeJeu mode)
    {
        GestionnaireJeu.Instance.ChoisirMode(mode);
        GestionnaireJeu.Instance.ChangerEtat(EtatJeu.EnCourse);
        panneau.SetActive(false);
        Time.timeScale = 1f;                              // la course démarre
    }
}