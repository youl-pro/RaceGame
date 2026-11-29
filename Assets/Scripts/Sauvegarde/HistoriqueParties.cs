using System;
using System.Collections.Generic;

[Serializable]
public class HistoriqueParties
{
    public List<PartieTerminee> parties = new List<PartieTerminee>();

    public void Ajouter(PartieTerminee partie)
    {
        parties.Add(partie);
    }

    // les meilleures parties : le temps le plus court en premier
    public List<PartieTerminee> Meilleures(int nombre)
    {
        List<PartieTerminee> triees = new List<PartieTerminee>(parties);
        triees.Sort((a, b) => a.temps.CompareTo(b.temps));
        if (triees.Count > nombre)
            triees.RemoveRange(nombre, triees.Count - nombre);
        return triees;
    }
}