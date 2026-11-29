using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class GestionnaireCourse : MonoBehaviour
{
    [SerializeField] private PointDeControle[] points;   // tous, y compris la ligne d'arrivée
    [SerializeField] private ControleVoiture[] voitures;
    [SerializeField] private bool raccourciDemo = true;  // touche T : termine la course (pour la démonstration)

    private Chronometre chrono = new Chronometre();
    private Dictionary<ControleVoiture, ProgressionCourse> progressions =
        new Dictionary<ControleVoiture, ProgressionCourse>();
    private bool courseTerminee;

    public float Temps => chrono.Temps;
    public event Action<string, float> CourseTerminee;   // nom du gagnant, temps

    private void Start()
    {
        int nombrePoints = 0;
        foreach (PointDeControle p in points)
            if (!p.EstLigneArrivee) nombrePoints++;

        foreach (ControleVoiture v in voitures)
            progressions[v] = new ProgressionCourse(nombrePoints);

        foreach (PointDeControle p in points)
            p.Franchi += SurPointFranchi;

        chrono.Demarrer();
    }

    private void Update()
    {
        chrono.MettreAJour(Time.deltaTime);

        // raccourci de démonstration : la touche T termine la course (la première voiture de la liste gagne)
        if (raccourciDemo && Keyboard.current != null
            && Keyboard.current[Key.T].wasPressedThisFrame && !courseTerminee)
            TerminerCourse(voitures[0]);
    }

    private void SurPointFranchi(PointDeControle point, ControleVoiture voiture)
    {
        if (courseTerminee) return;
        ProgressionCourse progression = progressions[voiture];

        if (point.EstLigneArrivee)
        {
            if (progression.FranchirArrivee())
                TerminerCourse(voiture);
        }
        else
        {
            progression.FranchirPoint(point.Numero);   // enregistré seulement s'il est dans le bon ordre
        }
    }

    private void TerminerCourse(ControleVoiture gagnant)
    {
        courseTerminee = true;
        chrono.Arreter();
        foreach (ControleVoiture v in voitures)
            v.ArreterVoiture();
        CourseTerminee?.Invoke(gagnant.name, chrono.Temps);
    }

    private void OnDestroy()
    {
        foreach (PointDeControle p in points)
            if (p != null) p.Franchi -= SurPointFranchi;
    }
}