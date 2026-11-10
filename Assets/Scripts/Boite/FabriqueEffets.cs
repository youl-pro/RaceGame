using UnityEngine;

public static class FabriqueEffets
{
    public static IEffet CreerAleatoire()
    {
        int choix = Random.Range(0, 3);   // 0, 1 ou 2

        switch (choix)
        {
            case 0: return new EffetBoost(1.5f, 2f);
            case 1: return new EffetRalentisseur(0.5f, 2f);
            default: return new EffetBombe(2f);
        }
    }
}