using System;

namespace SingletonExample
{
    // The Singleton Class
    public class OfficePrinter
    {
        // 1. The private static variable to hold the single instance.
        // This is the only "Printer" that will ever exist.
        private static OfficePrinter _instance;

        // We use this object to ensure the code is "thread-safe" (multiple people 
        // can't create a new printer at the exact same millisecond).
        private static readonly object _lock = new object();

        // 2. The Private Constructor
        // This prevents code outside this class from using 'new OfficePrinter()'.
        private OfficePrinter()
        {
            Console.WriteLine("--- PRINTER SYSTEM STARTUP: initializing the one and only printer... ---");
        }

        // 3. The Public Static Method (The Single Point of Access)
        // This is the "hallway" where everyone goes to get the printer.
        public static OfficePrinter GetInstance()
        {
            // We lock the code block so only one thread can check/create the instance at a time.
            lock (_lock)
            {
                // If the printer doesn't exist yet, create it.
                if (_instance == null)
                {
                    _instance = new OfficePrinter();
                }
                // If it already exists, just return the existing one.
                return _instance;
            }
        }

        // A simple method to simulate printing a document
        public void Print(string employeeName, string document)
        {
            Console.WriteLine($"Printer is processing '{document}' for {employeeName}.");
        }
    }

    // The Main Program simulating employees
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Office opens. Employees begin working.\n");

            // Employee 1 needs the printer.
            // They cannot say "new OfficePrinter()", they must ask GetInstance().
            OfficePrinter printerForAlice = OfficePrinter.GetInstance();
            printerForAlice.Print("Alice", "Quarterly Report");

            // Employee 2 needs the printer.
            OfficePrinter printerForBob = OfficePrinter.GetInstance();
            printerForBob.Print("Bob", "Resignation Letter");

            Console.WriteLine("\n--- Testing for Singleton property ---");

            // We compare the two variables to see if they are actually the exact same object.
            if (printerForAlice == printerForBob)
            {
                Console.WriteLine("Success! Alice and Bob are using the exact same printer instance.");
            }
            else
            {
                Console.WriteLine("Error! Different instances were created.");
            }

            Console.Read();
        }
    }
}
