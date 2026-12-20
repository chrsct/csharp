using System;

public class Variables {
    static void Main(string[] args) {
    
        /* 
            This file consists of: 
                1. Constant variables (known as 'const')
                2. Operators
                3. Different types of data types:
                    - string
                    - integer
                    - double
                    - boolean
                    - character
        */
        
        // Starts here:
        string str = "Word Example";
        int intgr = 51;
        double dbl = 75.95;
        bool truelse = false;
        char chr = 'A';

        // Operators
        int additon = 2 + 2;
        int subtraction = 3 - 2;
        int multiplication = 4 * 2;
        int division = 5 / 2;
        int modulus =  5 % 2;

        // Constant (Value Can't be reassigned/Changed)
        const string constantString = "Word Example";

        // Data types
        Console.WriteLine("Data types");
        Console.WriteLine(str);
        Console.WriteLine(intgr);
        Console.WriteLine(dbl);
        Console.WriteLine(truelse);
        Console.WriteLine(chr);

        // Operators
        Console.WriteLine("\nOperators");
        Console.WriteLine(additon);
        Console.WriteLine(subtraction);
        Console.WriteLine(multiplication);
        Console.WriteLine(division);
        Console.WriteLine(modulus);

        // Constant
        Console.WriteLine("\n Constant");
        Console.WriteLine(constantString);
    }
}