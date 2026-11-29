using System;
using UnityEngine;

public class PointDeControle : MonoBehaviour
{
    [SerializeField] private int numero;               // 0, 1, 2... dans l'ordre du circuit
    [SerializeField] private bool estLigneArrivee;     // à cocher pour la ligne départ/arrivée

    public int Numero => numero;
    public bool EstLigneArrivee => estLigneArrivee;

    public event Action<PointDeControle, ControleVoiture> Franchi;   // patron Observer

    private void OnTriggerEnter(Collider autre)
    {
        ControleVoiture voiture = autre.GetComponentInParent<ControleVoiture>();
        if (voiture == null) return;

      //  Debug.Log("Checkpoint touché : " + numero + " par " + voiture.name);
        Franchi?.Invoke(this, voiture);
    }

    // dessine la zone dans la vue Scene (rouge = arrivée, jaune = point de contrôle)
    private void OnDrawGizmos()
    {
        BoxCollider boite = GetComponent<BoxCollider>();
        if (boite == null) return;

        Gizmos.color = estLigneArrivee ? Color.red : Color.yellow;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.DrawWireCube(boite.center, boite.size);
    }

   

}