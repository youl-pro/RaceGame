using UnityEngine; // Permet d'utiliser les fonctionnalités de Unity, notamment Random.

public static class FabriqueEffets // Classe statique responsable de créer les différents effets.
{
    public static IEffet CreerAleatoire() // Crée et retourne un effet choisi aléatoirement.
    {
        int choix = Random.Range(0, 3); // Génère un nombre aléatoire : 0, 1 ou 2.

        switch (choix) // Vérifie le nombre obtenu pour déterminer quel effet créer.
        {
            case 0: return new EffetBoost(1.5f, 3f); // Crée un boost avec un multiplicateur de 1.5 pendant 3 secondes.

            case 1: return new EffetRalentisseur(0.5f, 2f); // Crée un ralentisseur avec un multiplicateur de 0.5 pendant 2 secondes.

            default: return new EffetBombe(2f); // Crée une bombe avec une durée de 2 secondes si aucun autre cas ne correspond.
        }
    }
}