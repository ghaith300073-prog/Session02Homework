using System;

namespace Session02Homework;

class program
{

    static void Main(string[] args)
    {
        //=============Exercise 1============
        //Console.Write("Enter your first name: ");
        //string first_name = Console.ReadLine();
        //Console.Write("Enter your father's name: ");
        //string father_name = Console.ReadLine();
        //Console.Write("Enter your last name: ");
        //string last_name = Console.ReadLine();
        //Console.WriteLine("Full name: " + first_name + " " + father_name + " " + last_name);
        //Console.WriteLine($"Full name: {first_name} {father_name} {last_name}");
        //Console.Write("Full name: ");
        //Console.Write(first_name + " ");
        //Console.Write(father_name + " ");
        //Console.WriteLine(last_name + " ");
        //===============Exercise 2=============
        //Console.Write("Enter your name: ");
        //string name = Console.ReadLine();
        //Console.Write("Enter your city: ");
        //string city = Console.ReadLine();
        //Console.WriteLine($"Wellcome {name} from {city}!");
        //Console.WriteLine("Have a nice day," + " " + name);
        //====================Exercise 3 =======================
        //Console.Write("Enter first number: ");
        //int n1 = Convert.ToInt32(Console.ReadLine());
        //Console.Write("Enter second number: ");
        //int n2 = Convert.ToInt32(Console.ReadLine());
        //Console.WriteLine($"{n1} + {n2} = {n1+n2}");
        //Console.WriteLine($"{n1} - {n2} = {n1 - n2}");
        //=================Exercise 4=======================
        //   Console.Write("Enter your age: ");
        //int age = Convert.ToInt32(Console.ReadLine());
        //   Console.WriteLine($"You were born in : {2026 - age}");
        //   Console.WriteLine($"After 10 years you will be : {age + 10}");
        //============ Exercise 5=============================
        //Console.Write("Product 1 name: ");
        //string product1 = Console.ReadLine();
        //Console.Write("Product 1 price: ");
        //double price1 = Convert.ToDouble(Console.ReadLine());
        //Console.Write("Product 2 name: ");
        //string product2 = Console.ReadLine();
        //Console.Write("Product 2 price: ");
        //double price2 = Convert.ToDouble(Console.ReadLine());
        //Console.WriteLine("______");
        //Console.WriteLine($"{product1}: {price1}");
        //Console.WriteLine($"{product2}: {price2}");
        //Console.WriteLine($"Total: {price1 + price2}");
        //=======================Exercise 6===============
        //Console.Write("Enter the first letter of your name: ");
        //char letter = Convert.ToChar(Console.ReadLine());
        //Console.Write("Do you like programming? (true/false): ");
        //bool answer = Convert.ToBoolean(Console.ReadLine());
        //Console.WriteLine($"Inital: {letter}");
        //Console.WriteLine($"Likes programming: {answer}");
        Console.Write("Name: ");
        string name = Console.ReadLine();
        Console.Write("Age: ");
        int age = Convert.ToInt32(Console.ReadLine());
        Console.Write("Height (m): ");
      double height = Convert.ToDouble(Console.ReadLine());
        Console.Write("Initial: ");
        char initial = Convert.ToChar(Console.ReadLine());
        Console.Write("Student? (true/false): ");
        bool student = Convert.ToBoolean(Console.ReadLine());
                Console.WriteLine("==========================");
                Console.WriteLine("     STUDENT CARD    ");
                Console.WriteLine("==========================");
                Console.WriteLine($"Name     : " + name);
                Console.WriteLine($"Age      : " + age);
                Console.WriteLine($"Height   :" + height + "m");
                Console.WriteLine($"Initial  : " + initial);
                Console.WriteLine($"Student? : " + student);
        Console.WriteLine("==========================");
        Console.Write("Press any key to exit...");
        Console.ReadKey();

            }
}

