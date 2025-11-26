namespace Task_3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //  Printer
            Printer printer = new Printer();
            printer.Print("This is Mr Adit Hacker");
            printer.Print(123);
            printer.Print("Have a wonderful day.! Mr Adit Don Don Don.Hjr namaste", 3);

            Console.WriteLine();

            // Teacher and derived classes
            NepaliTeacher nepaliTeacher = new NepaliTeacher();
            nepaliTeacher.Name = "Adit Tamang";
            nepaliTeacher.Teaching();
            nepaliTeacher.SalaryInfo();

            Console.WriteLine();

            EnglishTeacher englishTeacher = new EnglishTeacher();
            englishTeacher.Name = "Aabha";
            englishTeacher.Teaching();
            englishTeacher.SalaryInfo();

            Console.ReadLine();
        }
    }
}
