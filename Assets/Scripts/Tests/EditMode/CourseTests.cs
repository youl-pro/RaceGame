using NUnit.Framework;

public class CourseTests
{
    [Test]
    public void LeChronometreAvance()
    {
        Chronometre c = new Chronometre();
        c.Demarrer();
        c.MettreAJour(1.5f);
        Assert.AreEqual(1.5f, c.Temps, 0.001f);
    }

    [Test]
    public void LeChronometreArreteNAvancePlus()
    {
        Chronometre c = new Chronometre();
        c.Demarrer();
        c.MettreAJour(1f);
        c.Arreter();
        c.MettreAJour(5f);
        Assert.AreEqual(1f, c.Temps, 0.001f);
    }

    [Test]
    public void LeChronometreNAvancePasAvantLeDemarrage()
    {
        Chronometre c = new Chronometre();
        c.MettreAJour(2f);
        Assert.AreEqual(0f, c.Temps, 0.001f);
    }

    [Test]
    public void LePremierPointEstAccepte()
    {
        ProgressionCourse p = new ProgressionCourse(3);
        Assert.IsTrue(p.FranchirPoint(0));
    }

    [Test]
    public void UnPointDansLeMauvaisOrdreEstRefuse()
    {
        ProgressionCourse p = new ProgressionCourse(3);
        Assert.IsFalse(p.FranchirPoint(1));
    }

    [Test]
    public void LArriveeEstRefuseeSansTousLesPoints()
    {
        ProgressionCourse p = new ProgressionCourse(3);
        p.FranchirPoint(0);
        Assert.IsFalse(p.FranchirArrivee());
        Assert.IsFalse(p.Terminee);
    }

    [Test]
    public void LArriveeEstAccepteeApresTousLesPoints()
    {
        ProgressionCourse p = new ProgressionCourse(3);
        p.FranchirPoint(0);
        p.FranchirPoint(1);
        p.FranchirPoint(2);
        Assert.IsTrue(p.FranchirArrivee());
        Assert.IsTrue(p.Terminee);
    }

    [Test]
    public void ApresLArriveeAucunPointNEstAccepte()
    {
        ProgressionCourse p = new ProgressionCourse(1);
        p.FranchirPoint(0);
        p.FranchirArrivee();
        Assert.IsFalse(p.FranchirPoint(1));
    }
}