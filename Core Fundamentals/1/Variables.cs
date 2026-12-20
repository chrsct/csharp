using System;

public class Variables {
    static void Main(string[] args) {
    
        /* 
            This file consists of: 
                1. Constant variables (known as 'const')
                2. Different types of variables:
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

        // Constant (Value Can't be reassigned/Changed)
        const string constantString = "Word Example";

        // Display/Output
        Console.WriteLine(str);
        Console.WriteLine(intgr);
        Console.WriteLine(dbl);
        Console.WriteLine(truelse);
        Console.WriteLine(chr);

        Console.WriteLine(constantString);
    }
}