namespace ConsoleApp5
{
    class Program
    {
        enum WeekDays { Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday }
        struct Person { public string Name; public int Age; }
        enum Season { Spring, Summer, Autumn, Winter }
        [Flags] enum Permissions { None = 0, Read = 1, Write = 2, Delete = 4, Execute = 8 }
        enum Colors { Red, Green, Blue }
        struct Point { public double X; public double Y; }
        struct Human { public string Name; public int Age; }

        static void Main(string[] args)
        {
            #region Q1
            //Console.WriteLine("Q1: Days of the week:");
            //foreach (WeekDays d in Enum.GetValues(typeof(WeekDays)))
            //    Console.WriteLine(d);
            //Console.WriteLine();
            #endregion

            #region Q2
            //Console.WriteLine("Q2: Persons:");
            //Person[] arr = new Person[3];
            //arr[0].Name = "Ali"; arr[0].Age = 25;
            //arr[1].Name = "Sara"; arr[1].Age = 30;
            //arr[2].Name = "Omar"; arr[2].Age = 20;
            //foreach (var p in arr)
            //    Console.WriteLine("Name: " + p.Name + ", Age: " + p.Age);
            //Console.WriteLine();
            #endregion

            #region Q3
            //Console.Write("Q3: Enter a season: ");
            //string sInput = Console.ReadLine();
            //if (Enum.TryParse(sInput, true, out Season s))
            //{
            //    switch (s)
            //    {
            //        case Season.Spring: Console.WriteLine("March - May"); break;
            //        case Season.Summer: Console.WriteLine("June - August"); break;
            //        case Season.Autumn: Console.WriteLine("Sep - Nov"); break;
            //        case Season.Winter: Console.WriteLine("Dec - Feb"); break;
            //    }
            //}
            //else Console.WriteLine("Invalid season!");
            //Console.WriteLine();
            #endregion

            #region Q4
            //Permissions pms = Permissions.Read | Permissions.Write;
            //Console.WriteLine("Q4: " + pms);
            //pms |= Permissions.Execute;
            //Console.WriteLine("After add Execute: " + pms);
            //pms &= ~Permissions.Write;
            //Console.WriteLine("After remove Write: " + pms);
            //if ((pms & Permissions.Read) == Permissions.Read)
            //    Console.WriteLine("Has Read Permission");
            //Console.WriteLine();
            #endregion

            #region Q5
            //Console.Write("Q5: Enter a color: ");
            //string cInput = Console.ReadLine();
            //if (Enum.TryParse(cInput, true, out Colors c))
            //    Console.WriteLine(c + " is a primary color.");
            //else
            //    Console.WriteLine(cInput + " is not a primary color.");
            //Console.WriteLine();
            #endregion

            #region Q6
            //Console.WriteLine("Q6: Distance between two points:");
            //Point p1, p2;
            //Console.Write("Enter X1: "); p1.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y1: "); p1.Y = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter X2: "); p2.X = Convert.ToDouble(Console.ReadLine());
            //Console.Write("Enter Y2: "); p2.Y = Convert.ToDouble(Console.ReadLine());
            //double dist = Math.Sqrt(Math.Pow(p2.X - p1.X, 2) + Math.Pow(p2.Y - p1.Y, 2));
            //Console.WriteLine("Distance = " + dist);
            //Console.WriteLine();
            #endregion

            #region Q7
            //Console.WriteLine("Q7: Find oldest person:");
            //Human[] people = new Human[3];
            //for (int i = 0; i < people.Length; i++)
            //{
            //    Console.Write("Enter name of person " + (i + 1) + ": ");
            //    people[i].Name = Console.ReadLine();
            //    Console.Write("Enter age of " + people[i].Name + ": ");
            //    people[i].Age = Convert.ToInt32(Console.ReadLine());
            //}
            //Human oldest = people[0];
            //for (int i = 1; i < people.Length; i++)
            //    if (people[i].Age > oldest.Age) oldest = people[i];
            //Console.WriteLine("Oldest Person: " + oldest.Name + ", Age: " + oldest.Age);
            #endregion
        }
    }

}
