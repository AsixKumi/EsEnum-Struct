/******************************************************************************

Welcome to GDB Online.
GDB online is an online compiler and debugger tool for C, C++, Python, Java, PHP, Ruby, Perl,
C#, OCaml, VB, Swift, Pascal, Fortran, Haskell, Objective-C, Assembly, HTML, CSS, JS, SQLite, Prolog.
Code, Compile, Run and Debug online from anywhere in world.

*******************************************************************************/
using System;
using System.Collections.Generic;

enum TipoBiglietto
{
    Standard,
    Ridotto,
    VIP
}

enum StatoPrenotazione
{
    Prenotato,
    Pagato,
    Annullato
}

struct Biglietto
{
    public int numeroDiPosto;
    public TipoBiglietto tipo;
    public StatoPrenotazione stato;
    public DateTime data;
}

class Program
{
    static void Main()
    {
        List<Biglietto> biglietti = new List<Biglietto>();
        int scelta;

        do
        {
            Console.WriteLine("\n--- MENU CINEMA ---");
            Console.WriteLine("1. Crea biglietto");
            Console.WriteLine("2. Paga biglietto");
            Console.WriteLine("3. Annulla biglietto");
            Console.WriteLine("4. Visualizza biglietti");
            Console.WriteLine("0. Esci");
            Console.Write("Scelta: ");
            scelta = int.Parse(Console.ReadLine());

            switch (scelta)
            {
                case 1:
                    Biglietto b = new Biglietto();

                    Console.Write("Numero posto: ");
                    b.numeroDiPosto = int.Parse(Console.ReadLine());

                    Console.WriteLine("Tipo (0=Standard, 1=Ridotto, 2=VIP): ");
                    b.tipo = (TipoBiglietto)int.Parse(Console.ReadLine());

                    b.stato = StatoPrenotazione.Prenotato;
                    b.data = DateTime.Now;

                    biglietti.Add(b);
                    Console.WriteLine("Biglietto creato!");
                    break;

                case 2:
                    for (int i = 0; i < biglietti.Count; i++)
                        Console.WriteLine($"{i}) Posto {biglietti[i].numeroDiPosto} - {biglietti[i].stato}");

                    Console.Write("Indice biglietto da pagare: ");
                    int paga = int.Parse(Console.ReadLine());

                    if (paga >= 0 && paga < biglietti.Count)
                    {
                        Biglietto bp = biglietti[paga];
                        bp.stato = StatoPrenotazione.Pagato;
                        biglietti[paga] = bp;
                        Console.WriteLine("Biglietto pagato!");
                    }
                    break;

                case 3:
                    for (int i = 0; i < biglietti.Count; i++)
                        Console.WriteLine($"{i}) Posto {biglietti[i].numeroDiPosto} - {biglietti[i].stato}");

                    Console.Write("Indice biglietto da annullare: ");
                    int annulla = int.Parse(Console.ReadLine());

                    if (annulla >= 0 && annulla < biglietti.Count)
                    {
                        Biglietto ba = biglietti[annulla];
                        ba.stato = StatoPrenotazione.Annullato;
                        biglietti[annulla] = ba;
                        Console.WriteLine("Biglietto annullato!");
                    }
                    break;

                case 4:
                    for (int i = 0; i < biglietti.Count; i++)
                    {
                        Console.WriteLine(
                            $"{i}) Posto: {biglietti[i].numeroDiPosto}, " +
                            $"Tipo: {biglietti[i].tipo}, " +
                            $"Stato: {biglietti[i].stato}, " +
                            $"Data: {biglietti[i].data.ToString("dd/MM/yyyy")}"
                        );
                    }
                    break;
            }

        } while (scelta != 0);
    }
}
