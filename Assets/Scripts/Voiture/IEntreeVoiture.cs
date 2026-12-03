// Définit le contrat que doivent respecter les classes qui fournissent des commandes à la voiture.
public interface IEntreeVoiture
{
    CommandesVoiture Lire(); // Retourne les commandes de déplacement et d'action de la voiture.
}