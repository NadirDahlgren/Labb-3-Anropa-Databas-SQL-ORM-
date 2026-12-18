using Labb_3.Data;
using Labb_3.Models;
using System.Globalization;

namespace Labb_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            bool schoolMenu = true; 
            while (schoolMenu)
            {
                Console.WriteLine
                    ("Välkommen till Skoladministrationen!\n" +
                    "1. Visa alla studenter.\n" +
                    "2. Visa alla studenter i en viss klass.\n" +
                    "3. Lägg till ny student.\n" +
                    "4. Hämta information om personalen.\n" +
                    "5. Lägg till ny personal.\n" +
                    "6. Avsluta.");

                switch (IntInput())
                {
                    case 1:
                        ShowStudents(); 
                        break;
                    case 2:
                        ShowCertainStudents();
                        break;

                    case 3:
                        AddStudent();
                        break;

                    case 4:
                        ShowStaff();
                        break;

                    case 5:
                        AddStaff();
                        break;

                    case 6:
                        Console.WriteLine("Programmet har avslutats.");
                        schoolMenu = false;
                        break;

                    default:
                        Console.WriteLine("Felaktig inmatning. Ange ett giltigt heltal mellan 1-6. ");
                        break; 
                }

            }

        }
        static public int IntInput() //  Metod för felinmatning. // 
        {
            int userMenuOutput;
            while (!int.TryParse(Console.ReadLine(), out userMenuOutput))
            {
                Console.WriteLine("Felaktig inmatning. Ange ett giltigt heltal. ");
            }
            return userMenuOutput;
        }
        static void ShowStudents() //  Utskrivning av studenter //  
        {
            Console.WriteLine("Vad vill du sortera efter?\n" +
                "1. Förnamn\n" +
                "2. Efternamn");
            int sortBy = IntInput();

            // Felinmatning // 

            if (sortBy != 1 && sortBy != 2)
            {
                Console.WriteLine("Felaktigt val.");
                return;
            }

            Console.WriteLine("Hur vill du sortera studenterna?\n" +
                "1. Stigande\n" +
                "2. Fallande");

            using SchoolDbContext context = new SchoolDbContext();
            List<Student> students;

            //  Switch för sorteringen. // 

            switch (IntInput())
            {
                case 1:
                    if (sortBy == 1)
                        students = context.Students.OrderBy(s => s.Fornamn).ToList();
                    else
                        students = context.Students.OrderBy(s => s.Efternamn).ToList();
                    break;

                case 2: 
                    if (sortBy == 1)
                        students = context.Students.OrderByDescending(s => s.Fornamn).ToList();
                    else
                        students = context.Students.OrderByDescending(s => s.Efternamn).ToList();
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    return;
            }
            Console.Clear();
            foreach (var student in students)
            {
                Console.WriteLine($"{student.Fornamn} {student.Efternamn}");
            }

        }
        static void ShowCertainStudents() //  Utskrivning av specifika studenter. // 
        {
            //  Klasslista // 
            using SchoolDbContext context = new SchoolDbContext();
            Console.Clear();
            Console.WriteLine("Välj en klass med alla studenter:\n");
            var SchoolClass = context.Klasses.ToList();
            foreach (var item in SchoolClass)
            {
                Console.WriteLine($"{item.KlassId}. {item.Namn}");
            }
            int userClassChoice = IntInput();

            //  Felsökning //  
            if (!SchoolClass.Any(k => k.KlassId == userClassChoice))
            { 
                Console.WriteLine("Klassen finns inte i systemet.");
                return;
            }

            //  Sortering av elever //  
            Console.WriteLine("Vad vill du sortera efter?\n" +
                "1. Förnamn\n" +
                "2. Efternamn");

            int sortBy = IntInput();

            //  Felinmatning //  
            if (sortBy != 1 && sortBy != 2)
            {
                Console.WriteLine("Felaktigt val.");
                return;
            }

            Console.WriteLine("Hur vill du sortera studenterna?\n" +
                "1. Stigande\n" +
                "2. Fallande");

            List<Student> UserSchoolClass;
            switch (IntInput())
            {
                case 1: 
                    if (sortBy == 1)
                        UserSchoolClass = context.Students.Where(s => s.KlassId == userClassChoice).OrderBy(s => s.Fornamn).ToList();
                    else
                        UserSchoolClass = context.Students.Where(s => s.KlassId == userClassChoice).OrderBy(s => s.Efternamn).ToList();
                    break;

                case 2: 
                    if (sortBy == 1)
                        UserSchoolClass = context.Students.Where(s => s.KlassId == userClassChoice).OrderByDescending(s => s.Fornamn).ToList();
                    else
                        UserSchoolClass = context.Students.Where(s => s.KlassId == userClassChoice).OrderByDescending(s => s.Efternamn).ToList();
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    return;
            }
            Console.Clear();
            foreach (var student in UserSchoolClass)
            {
                Console.WriteLine($"Elev: {student.Fornamn} {student.Efternamn}");
            }
        }
        static void AddStudent() //  Addering av elev //  
        {
            using SchoolDbContext context = new SchoolDbContext(); 
            Student newStudent = new Student(); 
            bool userAddStudent = true;

            Console.WriteLine("Ny student:\n Ange förnamn:");
            while (userAddStudent)
            {
                Console.WriteLine
               ("1. Lägg till ett förnamn.\n" +
                "2. Lägg till ett efternamn.\n" +
                "3. Lägg till ett personnummer\n" +
                "4. Lägg till en adress.\n" +
                "5. Lägg till telefonnummer.\n" +
                "6. Välj klass. \n" +
                "7. Spara student \n" +
                "8. Avsluta");

                //  Switch för val av information //  
                switch (IntInput())
                {
                    case 1:
                        Console.WriteLine("Ange ett förnamn:");
                        newStudent.Fornamn = Console.ReadLine() ?? "";
                        break;
                    case 2:
                        Console.WriteLine("Ange ett efternamn:");
                        newStudent.Efternamn = Console.ReadLine() ?? "";
                        break;
                    case 3:
                        Console.WriteLine("Ange ett personnummer:");
                        newStudent.Personnummer = Console.ReadLine() ?? "";
                        break;
                    case 4:
                        Console.WriteLine("Ange en adress:");
                        newStudent.Adress = Console.ReadLine() ?? "";
                        break;
                    case 5:
                        Console.WriteLine("Ange ett telefonnummer:");
                        newStudent.Telefonnummer = Console.ReadLine() ?? "";
                        break;
                    case 6: // Klasslista  //  
                        var classes = context.Klasses.ToList();
                        foreach (var item in classes)
                        {
                            Console.WriteLine($"{item.KlassId}. {item.Namn}");
                        }
                        newStudent.KlassId = IntInput();
                        break;

                    case 7: //  Felsökning samt tillägg av student. //  
                        if (string.IsNullOrWhiteSpace(newStudent.Fornamn) || string.IsNullOrWhiteSpace(newStudent.Efternamn) || 
                            string.IsNullOrWhiteSpace(newStudent.Personnummer) || !context.Klasses.Any(k => k.KlassId == newStudent.KlassId))
                        {
                            Console.WriteLine("Obligatoriska uppgifter saknas eller klassen är ogiltig.");
                            break;
                        }
                        if (context.Students.Any(s => s.Personnummer == newStudent.Personnummer))
                        {
                            Console.WriteLine("Personnumret finns redan i databasen.");
                            break;
                        }
                        context.Students.Add(newStudent);
                        context.SaveChanges();

                        Console.WriteLine("Studenten har sparats!");
                        userAddStudent = false;
                        break;

                    case 8: // Avslut //  
                        userAddStudent = false;
                        break; 

                    default:
                        Console.WriteLine("Vänligen välj ett val mellan 1-8.");
                        break; 
                }
            }
         
        }
        static void ShowStaff() //  Personalinformation  //  
        {
            using SchoolDbContext context = new SchoolDbContext();
            Console.WriteLine("Vilken personal vill du visa? \n" +
                "0. All personal.");

            //  Yrkeslista //  
            var professions = context.Yrkes.ToList();
            foreach (var profession in professions)
            {
                Console.WriteLine($"{profession.YrkeId}. {profession.Namn}");
            }

            //  Felsökning //  
            int userchoice = IntInput();
            if (userchoice != 0 && !professions.Any(p => p.YrkeId == userchoice))
            { 
                Console.WriteLine("Felaktig yrkesval.");
                return;
            }

            IQueryable<Personal> staffQuery = context.Personals; // Fick hjälp av AI med denna. 
            if (userchoice != 0)
            {
                staffQuery = staffQuery.Where(p => p.YrkeId == userchoice);
            }

            //  Sortering av personal. //  
            Console.WriteLine("Vad vill du sortera efter?\n" +
                "1. Förnamn\n" +
                "2. Efternamn");

            //  Felsökning //  
            int sortBy = IntInput();
            if (sortBy != 1 && sortBy != 2)
            {
                Console.WriteLine("Felaktigt val.");
                return;
            }

            Console.WriteLine("Hur vill du sortera personalen?\n" +
                "1. Stigande\n" +
                "2. Fallande");
            List<Personal> personal;

            //  Felsökning //  
            switch (IntInput())
            {
                case 1:
                    if (sortBy == 1)
                        personal = staffQuery.OrderBy(s => s.Fornamn).ToList();
                    else
                        personal = staffQuery.OrderBy(s => s.Efternamn).ToList();
                    break;

                case 2:
                    if (sortBy == 1)
                        personal = staffQuery.OrderByDescending(s => s.Fornamn).ToList();
                    else
                        personal = staffQuery.OrderByDescending(s => s.Efternamn).ToList();
                    break;

                default:
                    Console.WriteLine("Ogiltigt val.");
                    return;
            }
            Console.Clear();
            foreach (var staff in personal)
            {
                Console.WriteLine($"{staff.Fornamn} {staff.Efternamn}");
            }
        }
        static void AddStaff() //  Addering av personal //  
        {
            using SchoolDbContext context = new SchoolDbContext();
            Personal newStaff = new Personal();
            bool userAddStaff = true;

            Console.WriteLine("Ny personal:\n Ange förnamn:");
            while (userAddStaff)
            {
                Console.WriteLine
               ("1. Lägg till ett förnamn.\n" +
                "2. Lägg till ett efternamn.\n" +
                "3. Lägg till ett personnummer\n" +
                "4. Lägg till en adress.\n" +
                "5. Lägg till telefonnummer.\n" +
                "6. Välj yrke. \n" +
                "7. Spara personal \n" +
                "8. Avsluta");

                //  Switch för val av information //  
                switch (IntInput())
                {
                    case 1:
                        Console.WriteLine("Ange ett förnamn:");
                        newStaff.Fornamn = Console.ReadLine() ?? "";
                        break;
                    case 2:
                        Console.WriteLine("Ange ett efternamn:");
                        newStaff.Efternamn = Console.ReadLine() ?? "";
                        break;
                    case 3:
                        Console.WriteLine("Ange ett personnummer:");
                        newStaff.Personnummer = Console.ReadLine() ?? "";
                        break;
                    case 4:
                        Console.WriteLine("Ange en adress:");
                        newStaff.Adress = Console.ReadLine() ?? "";
                        break;
                    case 5:
                        Console.WriteLine("Ange ett telefonnummer:");
                        newStaff.Telefonnummer = Console.ReadLine() ?? "";
                        break;
                    case 6: // Yrkes  //  
                        var professions = context.Yrkes.ToList();
                        foreach (var item in professions)
                        {
                            Console.WriteLine($"{item.YrkeId}. {item.Namn}");
                        }
                        newStaff.YrkeId = IntInput();
                        break;

                    case 7: //  Felsökning samt tillägg av student. //  
                        if (string.IsNullOrWhiteSpace(newStaff.Fornamn) || string.IsNullOrWhiteSpace(newStaff.Efternamn) ||
                            string.IsNullOrWhiteSpace(newStaff.Personnummer) || !context.Yrkes.Any(k => k.YrkeId == newStaff.YrkeId))
                        {
                            Console.WriteLine("Obligatoriska uppgifter saknas eller yrket är ogiltig.");
                            break;
                        }
                        if (context.Personals.Any(p => p.Personnummer == newStaff.Personnummer))
                        {
                            Console.WriteLine("Personnumret finns redan i databasen.");
                            break;
                        }
                        context.Personals.Add(newStaff);
                        context.SaveChanges();

                        Console.WriteLine("Personalen har sparats!");
                        userAddStaff = false;
                        break;

                    case 8: // Avslut //  
                        userAddStaff = false;
                        break;

                    default:
                        Console.WriteLine("Vänligen välj ett val mellan 1-8.");
                        break;
                }
            }

        }
    }
}
