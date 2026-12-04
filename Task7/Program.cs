using System;
using System.Text;

struct Student
{
    public string FullName;
    public int Group;
    public int[] Grades;
}

class Program
{
    static int ReadInt(string message)
    {
        int value;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Сан енгізіңіз: ");
        return value;
    }

    static void Main()
    {
    }
}