class Program
{
    static void Main()
    {
        NepaliTeacher nt = new NepaliTeacher { Name = "Ram" };
        nt.Teaching();      // "Teacher teaches in Nepali"
        nt.SalaryInfo();    // inherited

        EnglishTeacher et = new EnglishTeacher { Name = "Sita" };
        et.Teaching();      // "Teacher teaches in English"
        et.SalaryInfo();
    }
}