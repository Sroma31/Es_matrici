using System;

public class ManipolaMatrice
{
    int[,] a = new int[8, 8];

    public void CaricaMatrice()
    {
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                a[i, j] = new Random().Next(0, 24);
            }
        }
    }

    public void StampaMatrice()
    {
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                Console.Write(a[i, j] + "\t");
            }
            Console.WriteLine();
        }
    }

    public void ContaPari()
    {
        int contatore = 0;
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                if (a[i, j] % 2 == 0)
                {
                    contatore++;
                }
            }
        }
        Console.WriteLine("Numeri pari: " + contatore);
    }

    public void ContaDispari()
    {
        int contatore = 0;
        for (int i = 0; i < 8; i++)
        {
            for (int j = 0; j < 8; j++)
            {
                if (a[i, j] % 2 != 0)
                {
                    contatore++;
                }
            }
        }
        Console.WriteLine("Numeri dispari: " + contatore);
    }
}

















