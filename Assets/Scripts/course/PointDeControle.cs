using System; // Permet d'utiliser les événements et les délégués Action.
using UnityEngine; // Permet d'utiliser les fonctionnalités de Unity, notamment MonoBehaviour, Collider et Gizmos.

public class PointDeControle : MonoBehaviour // Classe qui représente un point de contrôle ou la ligne d'arrivée du circuit.
{
    [SerializeField] private int numero; // Numéro du point de contrôle pour identifier son ordre dans le circuit (0, 1, 2...).

    [SerializeField] private bool estLigneArrivee; // Indique si ce point correspond à la ligne d'arrivée.

    public int Numero => numero; // Permet aux autres classes de lire le numéro du point sans pouvoir le modifier directement.

    public bool EstLigneArrivee => estLigneArrivee; // Permet aux autres classes de savoir si ce point est la ligne d'arrivée.

    public event Action<PointDeControle, ControleVoiture> Franchi; // Événement Observer qui transmet le point franchi et la voiture concernée aux abonnés.

    private void OnTriggerEnter(Collider autre) // Méthode appelée automatiquement lorsqu'un objet entre dans la zone de déclenchement du point.
    {
        ControleVoiture voiture = autre.GetComponentInParent<ControleVoiture>(); // Recherche le composant ControleVoiture sur l'objet touché ou l'un de ses parents.

        if (voiture == null) return; // Arrête la méthode si l'objet entré dans la zone n'appartient pas à une voiture.

        Franchi?.Invoke(this, voiture); // Déclenche l'événement en transmettant ce point de contrôle et la voiture qui vient de le franchir.
    }

    // Dessine la zone dans la vue Scene (rouge = arrivée, jaune = point de contrôle).
    private void OnDrawGizmos() // Méthode Unity qui permet de dessiner des éléments visuels dans la fenêtre Scene.
    {
        BoxCollider boite = GetComponent<BoxCollider>(); // Récupère le BoxCollider attaché à cet objet.

        if (boite == null) return; // Arrête la méthode si aucun BoxCollider n'est présent.

        Gizmos.color = estLigneArrivee ? Color.red : Color.yellow; // Choisit le rouge pour l'arrivée et le jaune pour les autres points de contrôle.

        Gizmos.matrix = transform.localToWorldMatrix; // Utilise la position, la rotation et l'échelle de l'objet pour dessiner correctement la zone.

        Gizmos.DrawWireCube(boite.center, boite.size); // Dessine un cube vide correspondant aux dimensions du BoxCollider.
    }
}