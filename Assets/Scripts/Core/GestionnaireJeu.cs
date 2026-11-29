using System;
using UnityEngine;

public class GestionnaireJeu : MonoBehaviour
{
    public static GestionnaireJeu Instance { get; private set; }   // patron Singleton

    public EtatJeu EtatActuel { get; private set; } = EtatJeu.Menu;
    public ModeJeu Mode { get; private set; } = ModeJeu.DeuxJoueurs;

    public event Action<ModeJeu> ModeChoisi;      // prévient quand le joueur a choisi

    private void Awake()
    {
        if (Instance != null && Instance != this)   // un seul gestionnaire doit exister
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ChoisirMode(ModeJeu mode)
    {
        Mode = mode;
        ModeChoisi?.Invoke(mode);
    }

    public void ChangerEtat(EtatJeu nouvelEtat) { EtatActuel = nouvelEtat; }
}