    public class Chronometre
    {
        public float Temps { get; private set; }
        public bool EnMarche { get; private set; }

        public void Demarrer() { Temps = 0f; EnMarche = true; }
        public void Arreter() { EnMarche = false; }

        public void MettreAJour(float deltaTime)
        {
            if (EnMarche) Temps += deltaTime;
        }
    }





