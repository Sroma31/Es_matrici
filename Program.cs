namespace Es_matrici_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ManipolaMatrice matrice = new ManipolaMatrice();
            matrice.CaricaMatrice();
            matrice.StampaMatrice();
            matrice.ContaPari();
            matrice.ContaDispari();
        }
    }
}