/*
 * Faire un petit jeu de devinette sur la ligne de commande.
 * - On pige un nombre au hasard entre 0 et 100
 * - L'utilisateur essaie de deviner le nombre
 * - À chaque fois, on lui dit si son essai est trop petit, trop grand ou s'il a gagné
 * - Il a 10 essais pour deviner correctement. Sinon il a perdu.
 * - Si vous le voulez, partagez votre projet en liveShare pour faire tester par un collègue
 * 
 */

//Console.WriteLine("");
//Console.ReadLine();

//Random rand = new Random();
//jint nombre = rand.Next(1, 5);
//int entier = int.Parse("9");
//Console.WriteLine(entier);

class Program
{
    static void Main()
    {
        Console.WriteLine("J'ai un numéro");
        Random rand = new Random();
        int nombre = rand.Next(0, 100);
        for (int i = 0; i < 10; i++)
        {
            try
            {
                int guess = int.Parse(Console.ReadLine());
                if (guess == nombre)
                {
                    Console.WriteLine("Woah!");
                    break;
                }
                else if (guess > nombre)
                {
                    Console.WriteLine("Mon nombre est plus petit");
                }
                else if (guess < nombre)
                {
                    Console.WriteLine("Mon nombre est plus grand");
                }
            }
            catch (Exception e)
            {
                Console.WriteLine("Cooked");
                i--;
            }
        }

        Console.WriteLine("Mon nombre était " + nombre);
    }
}