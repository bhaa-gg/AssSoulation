using Common;
using System;
using System.Security.Claims;

namespace AssSoulation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region q1
            //Test test = new Test(); from Common in Class Liberary
            // from part 2 i made this :
            //I solved the questions by using enums (WeekDays, SeasOn, Colors, Permissions),
            //structs (Person, Point),
            //and functions(like calculating the distance).
            //I also organized the code inside a Common Class Library and tested everything with a Test class.
            #endregion



            // part 2
            #region q1
            //foreach (WeekDays day in Enum.GetValues<WeekDays>()) Console.WriteLine(day);
            #endregion

            #region q2
            //Person[] persons =
            //{
            //    new Person() {Age=20 , Name="Bahaa" },
            //    new Person() {Age=22 , Name="Ahmed" },
            //    new Person() {Age=26 , Name="Alaa" },
            //};
            //for (int i = 0; i < persons.Length; i++)
            //    Console.WriteLine(persons[i].ToString()); // here use my custom toString Function ;)
            #endregion

            #region q3
            //foreach (SeasOn item in Enum.GetValues<SeasOn>())
            //{
            //    Console.WriteLine(item );
            //}
            //SeasOn season;
            //do
            //{
            //    Console.Write("\nEnter Season :");
            //}
            //while (!Enum.TryParse<SeasOn>(Console.ReadLine(), out season));
            //switch (season)
            //    {
            //        case SeasOn.Spring:
            //            Console.WriteLine("Spring: March to May");
            //            break;
            //        case SeasOn.Summer:
            //            Console.WriteLine("Summer: June to August");
            //            break;
            //        case SeasOn.Autumn:
            //            Console.WriteLine("Autumn: September to November");
            //            break;
            //        case SeasOn.Winter:
            //            Console.WriteLine("Winter: December to February");
            //            break;
            //}
            #endregion

            #region q4
            //Permissions permissions = new Permissions();
            //// add delete and read
            //permissions |= Permissions.Delete;
            //permissions |= Permissions.Read;

            //// Check Write to add it 
            //permissions = (permissions & Permissions.Write) == 0  ? permissions | Permissions.Write : permissions;

            //if (permissions.HasFlag(Permissions.Read)) permissions &= ~Permissions.Read; 

            //Console.WriteLine(permissions);
            #endregion

            #region q5
            //Colors [] colors = Enum.GetValues<Colors>();
            //Console.Write("Enter Color Plese : ");
            //Enum.TryParse<Colors>(Console.ReadLine(), out Colors color);
            //Console.WriteLine(color == 0 ? "The color you entered is not a primary color." : color);
            #endregion

            #region q6
            // This code is not from ChatGPT I wrote it myself using all the topics I have learned
            //Console.Write("Enter X for Point 1: ");
            //double.TryParse(Console.ReadLine(), out double x1);

            //Console.Write("Enter Y for Point 1: ");
            //double.TryParse(Console.ReadLine(), out double y1);

            //Point p1 = new Point(x1, y1);

            //Console.Write("Enter X for Point 2: ");
            //double.TryParse(Console.ReadLine(), out double x2);

            //Console.Write("Enter Y for Point 2: ");
            //double.TryParse(Console.ReadLine(), out double y2);

            //Point p2 = new Point(x2, y2);

            //Console.WriteLine(Point.Clc_2_points_Distance(p1, p2));
            #endregion

            #region q7
            //Person[] persons = new Person[3];
            //int oldAge = 0;
            //int personIndex= 0;
            //for (int i = 0; i < persons.Length; i++)
            //{
            //    Console.Write($"Enter name of person {i + 1}: ");
            //    string ? name = Console.ReadLine() ;
            //    Console.Write($"Enter age of person {i + 1}: ");
            //    int.TryParse(Console.ReadLine(), out int age);
            //    persons[i] = new Person(name, age);
            //    if (age > oldAge)
            //    {
            //        oldAge = age;
            //        personIndex = i;

            //    }
            //}
            //Console.WriteLine($"\nThe oldest person is {persons[personIndex].Name} with age {persons[personIndex].Age}.");
            #endregion



        }
    }
}
