using System;

[Serializable]
public class PartieTerminee
{
    public string date;      // ex. "2026-11-26 14:30"
    public string mode;      // "2 joueurs" ou "Contre l'ordinateur"
    public string gagnant;
    public float temps;      // en secondes
}