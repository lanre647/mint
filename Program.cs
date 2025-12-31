using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

class Program
{
    static void Main()
    {
        var names = new List<string> { "lanre" };//sally
        var roles = new List<string> { "administrator", "user" };//user admin
        var separators = new List<string> { "", ".", "_" };

        // Use a StreamWriter to handle file writing efficiently
        using (StreamWriter file = new StreamWriter("usernames.txt"))
        {
            foreach (var n in names)
            {
                foreach (var r in roles)
                {
                    foreach (var sep in separators)
                    {
                        // Get the variations for both name and role
                        var nameVariants = GetVariants(n);
                        var roleVariants = GetVariants(r);

                        // Nested loops mimic the second itertools.product call
                        foreach (var nv in nameVariants)
                        {
                            foreach (var rv in roleVariants)
                            {
                                file.WriteLine($"{nv}{sep}{rv}");
                            }
                        }
                    }
                }
            }
        }

        Console.WriteLine("Usernames generated successfully in usernames.txt");
    }

    static List<string> GetVariants(string word)
    {
        if (string.IsNullOrEmpty(word)) return new List<string> { "" };

        return new List<string>
        {
            word,                                          // sally
            char.ToUpper(word[0]) + word.Substring(1),     // Sally
            word.ToUpper()                                 // SALLY
        };
    }
}
