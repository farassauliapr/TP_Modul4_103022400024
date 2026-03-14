using System;

namespace TP_MODUL4_103022400024
{
    class Program
    {
        static void Main(string[] args)
        {
            KodePos kode = new KodePos();

            Console.WriteLine("Batununggal : " + kode.getKodePos("Batununggal"));
            Console.WriteLine("Kujangsari  : " + kode.getKodePos("Kujangsari"));
            Console.WriteLine("Mengger     : " + kode.getKodePos("Mengger"));

            Console.WriteLine();

            DoorMachine door = new DoorMachine();
            door.BukaPintu();
            door.KunciPintu();
        }
    }
}