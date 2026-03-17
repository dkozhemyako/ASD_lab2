using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("Lab 1.2 - Hash Table");
        Console.WriteLine("1 - Level 1 (no collisions)");
        Console.WriteLine("2 - Level 2 (separate chaining)");
        Console.Write("Choose level (1 or 2): ");

        string choice = Console.ReadLine();

        if (choice == "1")
        {
            RunLevel1();
        }
        else if (choice == "2")
        {
            RunLevel2();
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }

    private static void RunLevel1()
    {
        Console.Write("Enter hash table size: ");
        string input = Console.ReadLine();

        int tableSize;
        bool parsed = int.TryParse(input, out tableSize);

        if (!parsed || tableSize <= 0)
        {
            Console.WriteLine("Invalid size. Please enter a positive integer.");
            return;
        }

        HashTableLevel1 hashTable = new HashTableLevel1(tableSize);

        Random randomGenerator = new Random();
        ParallelogramGenerator generator = new ParallelogramGenerator();

        int elementsToInsert = tableSize;

        int insertedCount = 0;
        int attempts = 0;
        int maxAttempts = tableSize * 200;

        while (insertedCount < elementsToInsert && attempts < maxAttempts)
        {
            Parallelogram parallelogram = generator.CreateRandom(randomGenerator);

            bool inserted = hashTable.Insert(parallelogram);
            if (inserted)
            {
                insertedCount++;
            }

            attempts++;
        }

        Console.WriteLine();
        Console.WriteLine("Inserted elements: " + insertedCount + " out of " + elementsToInsert);
        Console.WriteLine();

        hashTable.Print();

        if (insertedCount < elementsToInsert)
        {
            Console.WriteLine();
            Console.WriteLine("Note: Could not insert all elements without collisions for this table size.");
            Console.WriteLine("Try a larger table size or insert fewer elements.");
        }
    }

    private static void RunLevel2()
    {
        Console.Write("Enter hash table size: ");
        string input = Console.ReadLine();

        int tableSize;
        bool parsed = int.TryParse(input, out tableSize);

        if (!parsed || tableSize <= 0)
        {
            Console.WriteLine("Invalid size. Please enter a positive integer.");
            return;
        }

        HashTableLevel2Chaining hashTable = new HashTableLevel2Chaining(tableSize);

        Random randomGenerator = new Random();
        ParallelogramGenerator generator = new ParallelogramGenerator();

        int elementsToInsert = tableSize * 2;

        for (int i = 0; i < elementsToInsert; i++)
        {
            Parallelogram parallelogram = generator.CreateRandom(randomGenerator);
            hashTable.Insert(parallelogram);
        }

        Console.WriteLine();
        Console.WriteLine("Inserted elements: " + elementsToInsert);
        Console.WriteLine();

        hashTable.Print();
    }
}