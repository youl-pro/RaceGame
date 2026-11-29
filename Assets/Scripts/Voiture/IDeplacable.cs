using System.Collections;
using UnityEngine;
public interface IDeplacable
{
    void Avancer(float deltaTime);
    void Reculer(float deltaTime);

    float TournerGauche(float deltaTime);
    float TournerDroite(float deltaTime);

    void Freiner(float deltaTime);
    void Decelerer(float deltaTime);

    float Deplacer(float deltaTime);
}