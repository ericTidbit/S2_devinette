/*
 * Faire un petit jeu de devinette sur la ligne de commande.
 * - On pige un nombre au hasard entre 0 et 100
 * - L'utilisateur essaie de deviner le nombre
 * - À chaque fois, on lui dit si son essai est trop petit, trop grand ou s'il a gagné
 * - Il a 10 essais pour deviner correctement. Sinon il a perdu.
 * - Si vous le voulez, partagez votre projet en liveShare pour faire tester par un collègue
 * 
 */

Console.WriteLine("");
//Console.ReadLine();

Random rand = new Random();
int nombre = rand.Next(1, 5);
int entier = int.Parse("9");
Console.WriteLine(entier);