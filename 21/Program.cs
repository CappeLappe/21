using System;
using System.Xml.Linq;

class Program
{
    static void Main()
    { 
        int vinster = 0;
        int vinsterai = 0;
        Namn(vinster, vinsterai);
    }
    static void Namn(int vinster, int vinsterai)
    {
        Console.WriteLine("vad heter du?");
        string name = Console.ReadLine();
        Console.WriteLine($"välkommen {name} till 21 spelet!");
        Menu(name ,vinster, vinsterai);
    }
    static void Menu(string name, int vinster, int vinsterai)
    {
  
        Thread.Sleep(500);
        Console.WriteLine("1. 21");
        Thread.Sleep(500);
        Console.WriteLine("2. regler");
        Thread.Sleep(500);
        Console.WriteLine("3. avsluta");
        Thread.Sleep(500);
        Console.WriteLine("4. tidigare vinnare");
        switch (Console.ReadLine())
        {
            case "1":
                Game(name, vinster, vinsterai);
                break;
            case "2":
                Rules(name, vinster, vinsterai);
                break;
            case "3":
                Namn(vinster, vinsterai);
                break;
            case "4":
                winners(name, vinster, vinsterai);
                break;
            default:
                Console.WriteLine("ogiltigt val, försök igen");
                Namn(vinster, vinsterai);
                break;

        }
    }
    static void Game(string name, int vinster, int vinsterai)
    {
        Console.Clear();
        Random rand = new Random();
        int playerSum = 0;
        int dealerSum = 0;
        int x = rand.Next(2, 12);
        for (int i = 0; i < 2; i++)
        {
            playerSum += x;
        }
        if (playerSum == 22)
        {
            playerSum = 12;
        }
        else if (playerSum > 21)
        {
            Console.WriteLine("du förlorade!");
            vinsterai=vinsterai+1;
            Console.ReadKey();
            Console.Clear();
            Menu(name, vinster, vinsterai);
        }
            int y = rand.Next(2, 12);
        for (int i = 0; i < 2; i++)
        {
            dealerSum += y;
        }
        if (dealerSum == 22)
        {
            dealerSum = 12;
        }
        else if (dealerSum > 21)
        {
            Console.WriteLine("du vann!");
            vinster = vinster + 1;
            vinsterai=vinsterai + 0;
            Console.WriteLine("du har vunnit:" + vinster);
            Console.WriteLine("AI har vunnit:" + vinsterai);
            Console.ReadKey();
            Console.Clear();
            Menu(name, vinster, vinsterai);
        }
        if (dealerSum < 17)
        {
            while (dealerSum < 17)
            {
                int a = rand.Next(2, 12);
                dealerSum += a;
            }
        }
        if (dealerSum > 21)
        {
            Console.WriteLine("du vann!");
            vinster = vinster + 1;
            vinsterai = vinsterai + 0;
            Console.WriteLine("du har vunnit:" + vinster);
            Console.WriteLine("AI har vunnit:" + vinsterai);
            Console.ReadKey();
            Console.Clear();
            Menu(name, vinster, vinsterai);
        }
        Console.WriteLine($"din summa är {playerSum}");
        Console.WriteLine($"AI summa är {dealerSum}");
        Console.WriteLine("vill du dra ett kort till? (j/n)");
        string choice = Console.ReadLine();
        while (choice == "j")
        {
            int z = rand.Next(2, 12);
            playerSum += z;
            Console.WriteLine($"din summa är {playerSum}");
            Console.WriteLine($"AI summa är {dealerSum}");
            if (z== 11 && playerSum > 21)
            {
                playerSum = playerSum - 10;
            }
            if (playerSum > 21)
            {
                Console.WriteLine("du förlorade!");
                vinster = vinster + 0;
                vinsterai = vinsterai + 1;
                Console.WriteLine("du har vunnit:" + vinster);
                Console.WriteLine("AI har vunnit:" + vinsterai);
                Console.ReadKey();
                Console.Clear();
                Menu(name, vinster, vinsterai);
            }
            else if (playerSum == 21)
            {
                Console.WriteLine("du vann!");
                vinster = vinster + 1;
                vinsterai = vinsterai + 0;
                Console.WriteLine("du har vunnit:" + vinster);
                Console.WriteLine("AI har vunnit:" + vinsterai);
                Console.ReadKey();
                Console.Clear();
                Menu(name, vinster, vinsterai);
            }
            else if (playerSum < 21 && dealerSum < playerSum)
            {
                Console.WriteLine("oavgjort!");
                vinster = vinster + 0;
                vinsterai = vinsterai + 0;
                Console.WriteLine("du har vunnit:" + vinster);
                Console.WriteLine("AI har vunnit:" + vinsterai);
                Console.ReadKey();
                Console.Clear();
                Menu(name, vinster, vinsterai);
            }
            Console.WriteLine("vill du dra ett kort till? (j/n)");
            choice = Console.ReadLine();
        }
        while (choice == "n")
        {
            Console.WriteLine($"din summa är {playerSum}");
            Console.WriteLine($"AI summa är {dealerSum}");

            if (playerSum > dealerSum)
            {
                Console.WriteLine("du vann!");
                vinster = vinster + 1;
                vinsterai = vinsterai + 0;
                Console.WriteLine("du har vunnit:" + vinster);
                Console.WriteLine("AI har vunnit:" + vinsterai);
                Console.ReadKey();
                Console.Clear();
                Menu(name, vinster, vinsterai);
            }
            else if (playerSum < dealerSum)
            {
                Console.WriteLine("du förlorade!");
                vinster = vinster + 0;
                vinsterai = vinsterai + 1;
                Console.WriteLine("du har vunnit:" + vinster);
                Console.WriteLine("AI har vunnit:" + vinsterai);
                Console.ReadKey();
                Menu(name, vinster, vinsterai);
            }
            else if (playerSum == dealerSum)
            {
                Console.WriteLine("oavgjort!");
                vinster = vinster + 0;
                vinsterai = vinsterai + 0;
                Console.WriteLine("du har vunnit:" + vinster);
                Console.WriteLine("AI har vunnit:" + vinsterai);
                Console.ReadKey();
                Menu(name, vinster, vinsterai);
            }
            Console.WriteLine("vill du dra ett kort till? (j/n)");
            choice = Console.ReadLine();
        }
    }
    static void Rules(string name, int vinster, int vinsterai)
    {
        Console.Clear();
        Console.WriteLine("målet med spelet är att komma så nära 21 som möjligt utan att gå över");
        Console.WriteLine("om du går över 21 förlorar du automatiskt");
        Console.WriteLine("dealern drar kort tills den har minst 17");
        Console.WriteLine("om både du och dealern har samma summa blir det oavgjort");
        Thread.Sleep(5000);
        Console.Clear();
        Menu(name, vinster, vinsterai);
    }
    static void winners(string name, int vinster, int vinsterai)
    {
        Console.Clear();
        Console.WriteLine("tidigare vinnare:");
        Thread.Sleep(1000);
        Console.WriteLine(name + ": " + vinster);
        Thread.Sleep(1000);
        Console.WriteLine("Dator: " + vinsterai);
        Console.ReadKey();
        Console.Clear();
        Menu(name, vinster, vinsterai);
    }
}