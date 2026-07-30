namespace Studnt_Grades_Tracker
{
    internal class Program
    {
        enum Level
        {
            Freshman,
            Sophomore,
            Junior,
            Senior
        }

        static void Main(string[] args)
        {

            var studentBook = new Dictionary<string, List<double>>()
        {
                { "Ali", new List<double> { 75, 80, 68, 90 } },
                { "Sara", new List<double> { 35, 40, 28, 30 } },
                { "Omar", new List<double> { 55, 60, 50, 45 } },
                { "Mona", new List<double> { 15, 20, 10, 18 } },
                { "Youssef", new List<double> { 95, 88, 92, 100 } }
        };

            // Average 0.0 - 20 -> Freshman 
            // Average 20 - 40 -> Sophomore 
            // Average 40 - 60 -> Junior
            // Average 60 - 100 -> Senior 




            GeneratingReport(studentBook);



        }


        static public double CalculateAvg(List <double> grades)
        {
            double sum = 0;
            
            for(int i = 0; i < grades.Count; i++)
            {
                sum += grades[i];
            }

            return sum / grades.Count;

        }

        static public string RankingRules(double avg)
        {
            string studentRule;

            if (avg >= 0 && avg < 20) studentRule = Level.Freshman.ToString();

            else if (avg >= 20 && avg < 40) studentRule = Level.Sophomore.ToString();

            else if (avg >= 40 && avg < 60) studentRule = Level.Junior.ToString();

            else if (avg >= 60 && avg <= 100) studentRule = Level.Senior.ToString();

            else studentRule = "Undefined";

            return studentRule;

        }


        static public void GeneratingReport(Dictionary<string, List<double>> studentBook)
        {
            Console.WriteLine("\n---------------------------------");

            Console.WriteLine("  Student Grades Report");

            Console.WriteLine("---------------------------------");
            Console.WriteLine("---------------------------------");


            foreach (KeyValuePair<string, List<double>> student in studentBook)
            {
                double avg = CalculateAvg(student.Value);
                string studentRule = RankingRules(avg);

                Console.WriteLine($"\nName: {student.Key}");
                Console.WriteLine($"Average: {avg}");
                Console.WriteLine($"Level: {studentRule}");
                Console.WriteLine("\n---------------------------------");

            }

        }


    }
}
