using System;

class Program
{
    static void Main()
    {
        // Cidades
        string origem = "Araxá";
        string cidade1 = "Uberlândia";
        string cidade2 = "Goiânia";
        string cidade3 = "São Paulo";
        string cidade4 = "Belo Horizonte";

        // Distâncias
        int araxaUberlandia = 180;
        int uberlandiaGoiania = 340;
        int goianiaSaoPaulo = 930;
        int saoPauloBH = 590;
        int bhAraxa = 370;

        // Soma total
        int totalKm =
            araxaUberlandia +
            uberlandiaGoiania +
            goianiaSaoPaulo +
            saoPauloBH +
            bhAraxa;

        // Exibição do percurso
        Console.WriteLine("===== CAIXEIRO VIAJANTE =====\n");

        Console.WriteLine("Origem: " + origem + "\n");

        Console.WriteLine(origem + " -> " + cidade1 +
            " = " + araxaUberlandia + " km");

        Console.WriteLine(cidade1 + " -> " + cidade2 +
            " = " + uberlandiaGoiania + " km");

        Console.WriteLine(cidade2 + " -> " + cidade3 +
            " = " + goianiaSaoPaulo + " km");

        Console.WriteLine(cidade3 + " -> " + cidade4 +
            " = " + saoPauloBH + " km");

        Console.WriteLine(cidade4 + " -> " + origem +
            " = " + bhAraxa + " km");

        // Resultado final
        Console.WriteLine("\n=============================");
        Console.WriteLine("Menor caminho encontrado:");
        Console.WriteLine(
            "Araxá -> Uberlândia -> Goiânia -> São Paulo -> Belo Horizonte -> Araxá"
        );

        Console.WriteLine("\nTotal percorrido: " +
            totalKm + " km");

        Console.ReadKey();
    }
}