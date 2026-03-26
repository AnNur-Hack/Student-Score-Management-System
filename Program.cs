//STUDENT MANAGEMENT SCORE SYSTEM

var students = new Dictionary<string, int>();

while (true)
{
    Console.WriteLine("\n===MAIN MENU===");
    Console.WriteLine("1. Manage Students Score");
    Console.WriteLine("2. View Records");
    Console.WriteLine("3. Class Reports");
    Console.WriteLine("4. Exit Program");
    Console.WriteLine("Choose an option: ");
    
    string? mainChoice = Console.ReadLine();
    
    if (mainChoice == "4")
        break; // exit manage menu


    switch (mainChoice)
    {
        case "1":
            while (true)
            {
                Console.WriteLine("\n1. Add/Update Student");
                Console.WriteLine("2. Remove Student");
                Console.WriteLine("3. Back to Main Menu");
                Console.WriteLine("4. Choose an option: ");
                
                string? studentChoice = Console.ReadLine();
                
                if (studentChoice == "3")
                    break; // exit manage menu

                switch (studentChoice)
                {
                    case "1":
                        Console.Write("Enter name: ");
                        string? name = Console.ReadLine();
                        
                        Console.Write("Enter score: ");
                        if(int.TryParse(Console.ReadLine(), out int score))
                        {
                            if(score >= 0  && score <= 100 )
                            {
                                students[name] = score;
                            
                                Console.WriteLine($"Student {name} has been added to records.");
                            }
                            else
                            {
                                Console.WriteLine("Score must be 0-100");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid input");
                        }

                        Console.ReadKey();
                        break;
                    
                    case "2":
                        Console.Write("Enter name: ");
                        string? removeName = Console.ReadLine();

                        if (students.Remove(removeName))
                        {
                            Console.WriteLine($"Student {removeName} has been removed.");
                        }
                        else
                        {
                            Console.WriteLine($"Student {removeName} was not found.");
                        }
                        
                        Console.ReadKey();
                        break;
                    
                    case "3":
                        break;
                }
                
            }
            break;
        
        case "2":
            while (true)
            {
                Console.WriteLine("\n1. View All");
                Console.WriteLine("2. Search Students");
                Console.WriteLine("3. Back");
                Console.Write("Choose an option: ");
                
                string? viewChoice = Console.ReadLine();
                if (viewChoice == "3")
                    break;
                
                switch (viewChoice)
                {
                    case "1":
                        if (students.Count == 0)
                        {
                            Console.WriteLine("No students found.");
                        }
                        else
                        {
                            foreach (var s in students)
                            {
                                string grade;

                                if (s.Value >= 70) grade = "A";
                                else if (s.Value >= 60) grade = "B";
                                else if (s.Value >= 50) grade = "C";
                                else if (s.Value >= 45) grade = "D";
                                else if (s.Value >= 40) grade = "E";
                                else grade = "F";

                                Console.WriteLine(s.Key + " - " + s.Value + " (" + grade + ")");
                            }
                                
                        }
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;

                    case "2":
                        Console.WriteLine("enter name :");
                        string? searchStudent = Console.ReadLine();

                        if (students.ContainsKey(searchStudent))
                        {
                            int studentScore = students[searchStudent];
                            string grade;
                            if (studentScore >= 70)
                                grade = "A";
                            else if (studentScore >= 60)
                                grade = "B";
                            else if (studentScore >= 50)
                                grade = "C";
                            else if (studentScore >= 45)
                                grade = "D";
                            else if (studentScore >= 40)
                                grade = "E";
                            else
                                grade = "F";

                            Console.WriteLine(searchStudent + ": " + studentScore + " (" + grade + ")");
                        }
                        else
                        {
                            Console.WriteLine("Student not found.");
                        }

                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                    default:
                        Console.WriteLine("Invalid choice.");
                        Console.WriteLine("Press any key to continue...");
                        Console.ReadKey();
                        break;
                        }
                        
            }
            break;
                
        case "3":
            if (students.Count == 0)
            {
                Console.WriteLine("No students found.");
            }
            else
            {
                int totalStudents = students.Count;
                int sum = 0;
                int highestScore = int.MinValue;
                int lowestScore = int.MaxValue;
                
                foreach (var s in students)
                {
                    sum += s.Value;

                    if (s.Value > highestScore)
                        highestScore = s.Value;

                    if (s.Value < lowestScore)
                        lowestScore = s.Value;
                }

                double average = (double)sum / totalStudents;

                Console.WriteLine("Total Students: " + totalStudents);
                Console.WriteLine("Average Score: " + average);
                Console.WriteLine("Highest Score: " + highestScore);
                Console.WriteLine("Lowest Score: " + lowestScore);
            }
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;

        case "4":
            return;

        default:
            Console.WriteLine("Invalid choice.");
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
            break;
    }
            
                

}
        