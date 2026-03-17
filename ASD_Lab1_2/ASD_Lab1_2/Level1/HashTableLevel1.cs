using System;

public class HashTableLevel1
{
    private readonly Parallelogram[] table;
    private readonly int tableSize;

    public HashTableLevel1(int size)
    {
        if (size <= 0) throw new ArgumentException("Table size must be > 0");

        tableSize = size;
        table = new Parallelogram[tableSize];
    }

    private int GetKey(Parallelogram parallelogram)
    {
        double perimeter = parallelogram.Perimeter();
        int key = (int)Math.Round(perimeter * 1000.0); 
        return key;
    }

    private int GetIndexByDivisionMethod(int key)
    {
        return key % tableSize;
    }

    public bool Insert(Parallelogram parallelogram)
    {
        int key = GetKey(parallelogram);
        int index = GetIndexByDivisionMethod(key);

        if (table[index] != null)
        {
            return false; // позиція зайнята, колізія
        }

        table[index] = parallelogram;
        return true;
    }

    public void Print()
    {
        Console.WriteLine("Index | Key | Element");
        Console.WriteLine("----------------------------");

        for (int index = 0; index < tableSize; index++)
        {
            if (table[index] == null)
            {
                Console.WriteLine(index.ToString().PadLeft(5) + " | " + "-" + " | empty");
            }
            else
            {
                int key = GetKey(table[index]);
                Console.WriteLine(index.ToString().PadLeft(5) + " | " + key + " | " + table[index]);
            }
        }
    }
}