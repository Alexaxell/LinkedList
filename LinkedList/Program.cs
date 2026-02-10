using System.Collections.Generic;

namespace LinkedList
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Creazione lista
            LinkedList<string> lista = new LinkedList<string>();
            lista.AddLast("Luca");
            lista.AddLast("Giovanni");
            lista.AddLast("Marco");

            // Nodo iniziale
            LinkedListNode<string> corrente = lista.First;

            // 2. Stampa per 10 volte muovendosi in modo circolare
            for (int i = 0; i < 10; i++)
            {
                Console.WriteLine(corrente.Value);

                // Se esiste il successivo vai avanti, altrimenti torna al primo
                if (corrente.Next != null)
                {
                    corrente = corrente.Next;
                }
                else
                {
                    corrente = lista.First;
                }
            }

            // 3. Ricerca di un nome
            Console.WriteLine("\nInserisci nome da cercare:");
            string nome = Console.ReadLine();

            bool trovato = Cerca(lista, nome);

            if (trovato)
                Console.WriteLine("Nome trovato nella lista.");
            else
                Console.WriteLine("Nome NON trovato nella lista.");
        }

        static bool Cerca(LinkedList<string> lista, string nome)
        {
            foreach (string elemento in lista)
            {
                if (elemento == nome)
                    return true;
            }

            return false;
        }
    }
}
