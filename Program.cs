using System;
using System.Collections.Generic;
using System.IO;

namespace JobTracker
{
    class JobApplication
    {
        public string Company { get; set; }
        public string Role { get; set; }
        public DateTime? DateApplied { get; set; }   // the ? means "can be empty"
        public string Status { get; set; }

        public string ToFileLine()
        {
            string date = DateApplied.HasValue ? DateApplied.Value.ToString("yyyy-MM-dd") : "";
            return Company + "|" + Role + "|" + date + "|" + Status;
        }

        public static JobApplication FromFileLine(string line)
        {
            string[] parts = line.Split('|');
            var app = new JobApplication();
            app.Company = parts[0];
            app.Role = parts[1];
            DateTime parsed;
            app.DateApplied = DateTime.TryParse(parts[2], out parsed) ? (DateTime?)parsed : null;
            app.Status = parts[3];
            return app;
        }

        public override string ToString()
        {
            string date = DateApplied.HasValue ? DateApplied.Value.ToString("yyyy-MM-dd") : "date unknown";
            return Company + " | " + Role + " | " + date + " | " + Status;
        }
    }

    class Program
    {
        const string FileName = "applications.txt";

        static void Main(string[] args)
        {
            var applications = LoadApplications();

            while (true)
            {
                Console.WriteLine("\n1) Add  2) List  3) Update status  4) Quit");
                string choice = Console.ReadLine();

                if (choice == "1")
                {
                    var app = new JobApplication();
                    Console.Write("Company: "); app.Company = Console.ReadLine();
                    Console.Write("Role: "); app.Role = Console.ReadLine();
                    Console.Write("Date applied (yyyy-MM-dd), t for today, or Enter if unknown: ");
                    string dateText = Console.ReadLine().Trim().ToLower();

                    DateTime parsed;
                    if (dateText == "t")
                        app.DateApplied = DateTime.Today;
                    else if (DateTime.TryParse(dateText, out parsed))
                        app.DateApplied = parsed;
                    else
                        app.DateApplied = null;

                    app.Status = "Applied";
                    applications.Add(app);
                    SaveApplications(applications);
                    Console.WriteLine("Saved.");
                }
                else if (choice == "2")
                {
                    for (int i = 0; i < applications.Count; i++)
                        Console.WriteLine((i + 1) + ") " + applications[i]);
                }
                else if (choice == "3")
                {
                    for (int i = 0; i < applications.Count; i++)
                        Console.WriteLine((i + 1) + ") " + applications[i]);

                    Console.Write("Which number? ");
                    int number;
                    if (int.TryParse(Console.ReadLine(), out number) && number >= 1 && number <= applications.Count)
                    {
                        Console.Write("New status (e.g. Interview, Rejected, Offer): ");
                        applications[number - 1].Status = Console.ReadLine();
                        SaveApplications(applications);
                        Console.WriteLine("Updated.");
                    }
                    else
                    {
                        Console.WriteLine("Not a valid number.");
                    }
                }
                else if (choice == "4")
                {
                    break;
                }
            }
        }

        static List<JobApplication> LoadApplications()
        {
            var list = new List<JobApplication>();
            if (!File.Exists(FileName)) return list;

            foreach (string line in File.ReadAllLines(FileName))
            {
                if (line.Split('|').Length < 4) continue;   // skip broken lines
                list.Add(JobApplication.FromFileLine(line));
            }
            return list;
        }

        static void SaveApplications(List<JobApplication> applications)
        {
            var lines = new List<string>();
            foreach (var app in applications)
                lines.Add(app.ToFileLine());
            File.WriteAllLines(FileName, lines);
        }
    }
}