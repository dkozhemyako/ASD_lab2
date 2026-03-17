using System;

public class HashTableLevel2Chaining
{
    private readonly ChainNode[] table;
    private readonly int tableSize;

    public HashTableLevel2Chaining(int size)
    {
        if (size <= 0) throw new ArgumentException("Table size must be > 0");

        tableSize = size;
        table = new ChainNode[tableSize];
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

        ChainNode newNode = new ChainNode(key, parallelogram);

        if (table[index] == null)
        {
            table[index] = newNode;
            return true;
        }

        ChainNode currentNode = table[index];

        while (currentNode.Next != null)
        {
            currentNode = currentNode.Next;
        }

        currentNode.Next = newNode;
        return true;
    }

    public void Print()
    {
        Console.WriteLine("Index | Chain");
        Console.WriteLine("------------------------------------------------------------");

        for (int index = 0; index < tableSize; index++)
        {
            Console.Write(index.ToString().PadLeft(5) + " | ");

            if (table[index] == null)
            {
                Console.WriteLine("empty");
                continue;
            }

            ChainNode currentNode = table[index];
            while (currentNode != null)
            {
                Console.Write("[key=" + currentNode.Key + "] " + currentNode.Value);

                if (currentNode.Next != null)
                    Console.Write(" -> ");

                currentNode = currentNode.Next;
            }

            Console.WriteLine();
        }
    }
}