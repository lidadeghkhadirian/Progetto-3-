using System;
using System.Security.Principal;
using System.Xml.Linq;
using System.Xml.Schema;

namespace Progetto_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //int[] numeri = { 1, 2, 3, 4, 5 };
            //Console.WriteLine(numeri[0]);

            //numeri[4] = 10; //modificato la variabile
            //Console.WriteLine(numeri[4]);


            //string[] nomi = { "Alice", "Bob", "Charlie" };
            //string nome = nomi[1];
            //nome = "Marco";
            //Console.WriteLine(nome);

            //Console.WriteLine (nomi "Bob"); 
            //nomi["Bob"] = "Marco";         
            //Console.WriteLine(nomi ["Bob"]);


            //double[] prezzi = new double[5];
            //prezzi[0] = 9.99;
            //Console.WriteLine(prezzi[0]);

            //char[] caratteri = new char[] {'a', 'b', 'c', 'd'};



            // for (int i = 0; i < numeri.Length; i++) ;
            //{
            //Console.WriteLine($"indice {i}, valore: {numeri[int]}");


            //}

            //int[,] matrice = { { 1, 2, 3 }, { 4, 5, 6 }, { 7, 8, 9 } }; // Dichiarazione e inizializzazione di un array bidimensionale


            //// Iterazione sugli elementi dell'array bidimensionale
            //for (int i = 0; i < 3; i++) ; // Ciclo per le righe della matrice
            //{
            //    for (int j = 0; j < 3; j++) ; // Ciclo per le colonne della matrice
            //    {
            //        Console.Write(matrice[i, j] + " "); // Stampa ogni elemento della matrice
            //    }
            //    Console.WriteLine(); // Nuova riga dopo ogni riga della matrice
            //}

            int[,,] arraytred =
            {
               {{1, 2 } , {3, 4 } },
               {{5, 6 } , {7, 8 } }

            };

            //Console.WriteLine(arraytred[0,0,0]);
            //Console.WriteLine(arraytred[1,1,1]);
            //Console.WriteLine(arraytred[0,1,1]);

            string[,,] animali3D = 
            {
                { {"Cane", "Gatto", "Topo"}, {"Elefante", "Leone", "Tigre"}, {"Orso", "Lupo", "Volpe"} },
                { {"Aquila", "Falco", "Gufo"}, {"Pinguino", "Squalo", "Delfino"}, {"Balena", "Polpo", "Stella Marina"} },
                { {"Rana", "Serpente", "Lucertola"}, {"Coccodrillo", "Iguana", "Camaleonte"}, {"Tartaruga", "Cervo", "Alce"} }
            }; // Dichiarazione e inizializzazione di un array tridimensionale

            //Console.WriteLine(animali3D[0,0,0]); //Cane
            //Console.WriteLine(animali3D[1,1,1]); //Squalo
            //Console.WriteLine(animali3D[2,2,2]); //Alce
            //ciclo sulle pagine dell'array


            //for (int i = 0; i < 3; i++) //pagine
            //{
            //    for (int j = 0; j < 3; j++) //le righe
            //    {

            //        for (int k = 0; k < 3; k++) //le colonne
            //        {

            //            Console.WriteLine(animali3D[i, j, k] + " ");



            //        }

            //        Console.WriteLine();
            //    }
            //    Console.WriteLine();


            //}
            //Console.WriteLine();

            for (int i = 0; i < 3; i++) // Ciclo per le "pagine" dell'array tridimensionale
            {
                for (int j = 0; j < 3; j++) // Ciclo per le righe della "pagina"
                {
                    for (int k = 0; k < 3; k++) // Ciclo per le colonne della riga
                    {
                        Console.Write(animali3D[i, j, k] + " "); // Stampa ogni elemento dell'array tridimensionale
                    }
                    Console.WriteLine(); // Nuova riga dopo ogni riga della "pagina"
                }
                Console.WriteLine(); // Nuova riga dopo ogni "pagina"
            }



        }
            
            
            
    }

}
        

    

