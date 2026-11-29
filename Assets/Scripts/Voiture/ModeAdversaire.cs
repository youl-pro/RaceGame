using UnityEngine;

public class ModeAdversaire : MonoBehaviour
{
    [SerializeField] private EntreeClavier clavier;
    [SerializeField] private EntreeOrdinateur ordinateur;

    private ControleVoiture controle;

    private void Start()
    {
        controle = GetComponent<ControleVoiture>();
        GestionnaireJeu.Instance.ModeChoisi += Appliquer;      // patron Observer
        Appliquer(GestionnaireJeu.Instance.Mode);
    }

    private void Appliquer(ModeJeu mode)
    {
        bool solo = mode == ModeJeu.SoloOrdinateur;
        ordinateur.enabled = solo;
        clavier.enabled = !solo;
        controle.ChoisirEntree();
    }

    private void OnDestroy()
    {
        if (GestionnaireJeu.Instance != null)
            GestionnaireJeu.Instance.ModeChoisi -= Appliquer;
    }
}