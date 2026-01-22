using System;

class OurMovies
{
    static void Main()
    {
        string[] movies =
    {
    "My Oxford Year",
    "Five Feet Apart",
    "Purple Hearts"
    };
    
        Console.WriteLine("Did you like the movie that Marie recommended you?");
        string? answer8 = Console.ReadLine();
        if(answer8 == "Yes")
        {
            Console.WriteLine("That's good, you guys seem to enjoy similar things!!");
        }
        
        else
            {
            Console.WriteLine("Oh well, it happens, next time you will have better luck.");
        }
    
    
        Random rand2 = new Random();
        int pick2 = rand2.Next(movies.Length);
        string suggestedMovie = movies[pick2];
        Console.WriteLine("Vamos a ver:" + suggestedMovie);
        
        
        string[] mequieresono = { "Si", "No"};
        Random siono = new Random();
        int pick1 = siono.Next(mequieresono.Length);
        Console.WriteLine("Ella me quiere?" + mequieresono[pick1]);
        
        string[] Bimbines = { "4cm", "20cm", "12cm" };
        Random penes = new Random();
        int pick = penes.Next(Bimbines.Length);
        Console.WriteLine("Te tocara coger uno de: " + Bimbines[pick]);
        
        Random rand = new Random();
        int number = rand.Next(1, 11);
        Console.WriteLine(number);
        
            Console.WriteLine("Have you been watching movies?");
            string? answer1 = Console.ReadLine();
            Console.WriteLine("You said: " + answer1);
            
            Console.WriteLine("who do you watch them with?");
            string? answer2 = Console.ReadLine();
            Console.WriteLine("You said: " + answer2);
            
            Console.WriteLine("Is she your girlfriend?");
            string? answer3 = Console.ReadLine();
            Console.WriteLine("You said: " + answer3);
            
            Console.WriteLine("Are you sure?");
            string? answer4 = Console.ReadLine();
            Console.WriteLine("You said: " + answer4);
            
            Console.WriteLine("What has been your favorite one yet?");
            string? answer5 = Console.ReadLine();
            Console.WriteLine("You said: " + answer5);
            
            
            Console.WriteLine("Did you cry?");
            string? answer6 = Console.ReadLine();
            Console.WriteLine("You said: " + answer6);
            
             Console.WriteLine("How about Marie?");
            string? answer7 = Console.ReadLine();
            Console.WriteLine("You said: " + answer7);
            
        

        }
    }

