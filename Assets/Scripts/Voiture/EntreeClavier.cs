using UnityEngine;
using UnityEngine.InputSystem;

public class EntreeClavier : MonoBehaviour, IEntreeVoiture
{
    public Key toucheAvancer = Key.W;
    public Key toucheReculer = Key.S;
    public Key toucheGauche = Key.A;
    public Key toucheDroite = Key.D;
    public Key toucheZero = Key.C;           // frein
    public Key toucheUtiliser = Key.Space;   // utiliser l'objet gardé

    public CommandesVoiture Lire()
    {
        Keyboard clavier = Keyboard.current;    //On récupère le clavier actuellement utilisé par Unity.
        CommandesVoiture c = new CommandesVoiture();

        c.Avancer = clavier[toucheAvancer].isPressed;
        c.Reculer = clavier[toucheReculer].isPressed;
        c.Gauche = clavier[toucheGauche].isPressed;
        c.Droite = clavier[toucheDroite].isPressed;
        c.Frein = clavier[toucheZero].isPressed;
        c.Utiliser = clavier[toucheUtiliser].wasPressedThisFrame; // declencer l'Effet Reservée une fois lorsque le joueur Touche.

        return c;
    }
}