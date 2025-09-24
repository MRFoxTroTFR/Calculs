using System;

namespace Calculs
{
    /// <summary>
    /// Application Calculs : addition ou multiplication de 2 nombres
    /// </summary>
    class Program
    {
        static void Main(string[] args)
        {
            // variables 
            Random rand = new Random(); // outil de génération de nombre aléatoire
            int val1, val2; // mémorisation de nombres aléatoires
            int solution; // calcul de la solution
            int reponse; // saisie de la réponse de l'utilisateur
            int choix; // saisie du choix de l'utilsiateur
            bool correct;
            bool correct2;

            // boucle sur le menu
            choix = 1;
            while (choix != 0)
            {
                correct = false;
                while (!correct)
                {
                    try
                    {
                        // affiche le menu et saisi le choix
                        Console.WriteLine("Addition ....................... 1");
                        Console.WriteLine("Multiplication ................. 2");
                        Console.WriteLine("Quitter ........................ 0");
                        Console.Write("Choix :                          ");
                        choix = int.Parse(Console.ReadLine());
                        // traitement des choix
                        switch (choix)
                        {
                            // choix de l'addition
                            case 1:
                                correct2 = false;
                                val1 = rand.Next(1, 10);
                                val2 = rand.Next(1, 10);
                                while (!correct2)
                                {
                                    try
                                    {
                                        // saisie de la réponse
                                        Console.Write(val1 + " + " + val2 + " = ");
                                        reponse = int.Parse(Console.ReadLine());
                                        // comparaison avec la bonne réponse
                                        solution = val1 + val2;
                                        if (reponse == solution)
                                        {
                                            Console.WriteLine("Bravo !");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Faux : " + val1 + " + " + val2 + " = " + solution);
                                        }
                                        correct2 = true;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Erreur de saisie : veillez saisir un nombre enetier");
                                    }
                                }
                                correct = true;
                            break;
                            // choix de la multiplication
                            case 2:
                                correct2 = false;
                                val1 = rand.Next(1, 10);
                                val2 = rand.Next(1, 10);
                                while (!correct2)
                                {
                                    try
                                    {
                                        // saisie de la réponse
                                        Console.Write(val1 + " x " + val2 + " = ");
                                        reponse = int.Parse(Console.ReadLine());
                                        // comparaison avec la bonne réponse
                                        solution = val1 * val2;
                                        if (reponse == solution)
                                        {
                                            Console.WriteLine("Bravo !");
                                        }
                                        else
                                        {
                                            Console.WriteLine("Faux : " + val1 + " x " + val2 + " = " + solution);
                                        }
                                        correct2 = true;
                                    }
                                    catch
                                    {
                                        Console.WriteLine("Erreur de saisie : veillez saisir un nombre entier");
                                    }
                                }
                                correct = true;
                            break;
                                // choix de quitter
                            case 0:
                                correct = true;
                            break;
                            default:
                                Console.WriteLine("Erreur de saisie");
                            break;
                        }
                    }
                    catch
                    {
                        Console.WriteLine("Erreur de saisie");
                    }
                }
            }
        }
    }
}