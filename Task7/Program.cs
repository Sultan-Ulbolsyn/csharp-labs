using System;
using System.Text;

struct Student
{
    public string FullName;
    public string Group;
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

    static int ReadGrade(string message)
    {
        int value = ReadInt(message);
        while (value < 1 || value > 5)
        {
            Console.Write("Баға 1-ден 5-ке дейін болуы керек. ");
            value = ReadInt(message);
        }
        return value;
    }

    static void BubbleSort(Student[] a)
    {
        for (int i = 0; i < a.Length - 1; i++)
        {
            for (int j = 0; j < a.Length - 1 - i; j++)
            {
                if (string.CompareOrdinal(a[j].Group, a[j + 1].Group) > 0)
                {
                    Student temp = a[j];      
                    a[j] = a[j + 1];
                    a[j + 1] = temp;
                }
            }
        }
    }

    static void SearchHighAverage(Student[] a)
    {
        bool found = false;
        Console.WriteLine();
        Console.WriteLine("Орта баллы 4,0-ден жоғары студенттер:");

        for (int i = 0; i < a.Length; i++)
        {
            int sum = 0;
            for (int j = 0; j < a[i].Grades.Length; j++)
                sum += a[i].Grades[j];

            double avg = sum / 5.0;   

            if (avg > 4.0)
            {
                Console.WriteLine($"{a[i].FullName}, {a[i].Group}, орта балл: {avg:F2}");
                found = true;
            }
        }

        if (!found)
            Console.WriteLine("табылмады");
    }
    static void PrintTable(Student[] students)
    {
        Console.WriteLine();
        Console.WriteLine($"{"№",-4}{"Аты-жөні",-26}{"Топ",-14}{"Бағалар",-15}");
        Console.WriteLine(new string('-', 59));
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"{i + 1,-4}{students[i].FullName,-26}{students[i].Group,-14}{string.Join(" ", students[i].Grades),-15}");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Student[] students = new Student[5];

        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"--- {i + 1}-студент ---");

            if (i == 0)
            {
                
                students[i].FullName = "Сұлтан Ұлболсын";
                students[i].Group = "ИСк-25-3а";
                Console.WriteLine("Аты-жөні: " + students[i].FullName);
                Console.WriteLine("Топ: " + students[i].Group);
            }
            else
            {
                Console.Write("Аты-жөні: ");
                students[i].FullName = Console.ReadLine() ?? "";
                Console.Write("Топ: ");
                students[i].Group = Console.ReadLine() ?? "";
            }

            students[i].Grades = new int[5];
            for (int j = 0; j < 5; j++)
                students[i].Grades[j] = ReadGrade($"{j + 1}-баға: ");
        }

        Console.WriteLine();
        Console.WriteLine("Енгізілген жазбалар:");
        PrintTable(students);

        BubbleSort(students);

        Console.WriteLine();
        Console.WriteLine("Топ бойынша сұрыпталған кесте:");
        PrintTable(students);

        SearchHighAverage(students);
    }
}