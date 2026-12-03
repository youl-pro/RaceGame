using UnityEngine;
using UnityEngine.InputSystem;

public class EntreeClavier : MonoBehaviour, IEntreeVoiture
{
    public Key toucheAvancer = Key.W; // Définit la touche pour avancer.
    public Key toucheReculer = Key.S; // Définit la touche pour reculer.
    public Key toucheGauche = Key.A; // Définit la touche pour tourner à gauche.
    public Key toucheDroite = Key.D; // Définit la touche pour tourner à droite.
    public Key toucheZero = Key.C; // Définit la touche pour freiner.
    public Key toucheUtiliser = Key.Space; // Définit la touche pour utiliser l'effet en réserve.

    // Lit les touches du clavier et retourne les commandes demandées par le joueur.
    public CommandesVoiture Lire()
    {
        Keyboard clavier = Keyboard.current; // Récupère le clavier actuellement utilisé par Unity.
        CommandesVoiture c = new CommandesVoiture(); // Crée un nouvel ensemble de commandes.

        c.Avancer = clavier[toucheAvancer].isPressed; // Vérifie si la touche pour avancer est maintenue.
        c.Reculer = clavier[toucheReculer].isPressed; // Vérifie si la touche pour reculer est maintenue.
        c.Gauche = clavier[toucheGauche].isPressed; // Vérifie si la touche pour tourner à gauche est maintenue.
        c.Droite = clavier[toucheDroite].isPressed; // Vérifie si la touche pour tourner à droite est maintenue.
        c.Frein = clavier[toucheZero].isPressed; // Vérifie si la touche de freinage est maintenue.
        c.Utiliser = clavier[toucheUtiliser].wasPressedThisFrame; // Détecte une nouvelle pression pour utiliser l'effet en réserve.

        return c; // Retourne toutes les commandes détectées.
    }
}