
//**************************************************************
// Author: Chad Orr
// Date: 4-6-2026
// Description: Homework 9
// real-world appointment and reminder system
//**************************************************************

using System;
using System.Collections.Generic;

namespace AppointmentTracker
{
    public class Appointment
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime StartDate { get; set; }

        public Appointment(DateTime startDate, string title, string description)
        {
            StartDate = startDate;
            Title = title;
            Description = description;

        }
    }

    class Program
    {
        static void Main()
        {
            // create the list to hold the appointments
            List<Appointment> appointments = new List<Appointment>();
                       
            while (true)
            {
                // write all the options for user to input
                Console.WriteLine("Appointment and Reminder System");
                Console.WriteLine();
                Console.WriteLine("1. Add Appointment");
                Console.WriteLine("2. View All Appointments");
                Console.WriteLine("3. View Upcoming (Next 7 Days)");
                Console.WriteLine("4. Search Appointments");
                Console.WriteLine("5. Exit");

                string choice = Console.ReadLine();
                                
                switch (choice)
                {
                    // add an appointment
                    case "1":

                        Console.WriteLine("New Appointment Title: ");
                        string newApptTitle = Console.ReadLine();
                        Console.WriteLine("New Appointment Description: ");
                        string newApptDesc = Console.ReadLine();
                        Console.WriteLine("New Appointment Date and Time: ");
                        string newApptDateTime = Console.ReadLine();
                        // use TryParse
                        if (DateTime.TryParse(newApptDateTime, out DateTime timeResult))
                        {
                            // if TryParse recognizes the user input format assign timeResult to the startDate parameter
                            // in Appointmnet and assign the 2 strings to the other parameters
                            var newAppointment = new Appointment(timeResult, newApptTitle, newApptDesc);
                            Console.WriteLine("Appointment added successfully");
                            appointments.Add(newAppointment);
                        }
                        else
                        {
                            Console.WriteLine("Invalid date/time format.");
                        }
                        break;

                    // view all appointments
                    case "2":
                        // if appointments list is empty
                        if (appointments.Count == 0)
                        {
                            Console.WriteLine("There are currently no appointments.");
                        }
                        // when not empty
                        else
                        {
                            // sort before they get displayed
                            appointments.Sort((a, b) => a.StartDate.CompareTo(b.StartDate));

                            // foreach loop searches each entry in appointments and writes them all
                            foreach (var appt in appointments)
                            {
                                Console.WriteLine($"[{appt.StartDate}] {appt.Title}");
                                Console.WriteLine($"{appt.Description}");                                
                            }
                        }
                        break;

                    // view appointments within next 7 days
                    case "3":
                        // new variables that use Now to set current time to now and AddDays(7) to add 7 days
                        DateTime now = DateTime.Now;
                        DateTime nextWeek = now.AddDays(7);
                        // set a bool to false and chage to true if there are appointments set within 7 days
                        bool found = false;

                        // sort before they get displayed
                        appointments.Sort((a, b) => a.StartDate.CompareTo(b.StartDate));

                        foreach (var appt in appointments)
                        {
                            // if there are any appointments that are greater than now and less than
                            // 7 days from now write them
                            if (appt.StartDate >= now && appt.StartDate <= nextWeek)
                            {
                                Console.WriteLine($"[{appt.StartDate}] {appt.Title}");
                                Console.WriteLine($"{appt.Description}");                                
                                found = true;
                            }
                        }

                        // if no appointmetns were found the bool stays false
                        if (!found)
                        {
                            Console.WriteLine("There are currently no appointments scheduled within the next 7 days.");
                        }
                        break;

                    // search for keywords
                    case "4":
                        Console.Write("Enter keyword to search: ");
                        string keyword = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(keyword))
                        {
                            Console.WriteLine("Invalid keyword input");
                            break;
                        }

                        keyword = keyword.ToLower();

                        foreach (var appt in appointments)
                        {
                            // ToLower() everything so there are no case problems, use Contains() to search
                            // Title and Description strings for matches
                            if (appt.Title.ToLower().Contains(keyword) || appt.Description.ToLower().Contains(keyword))
                            {
                                Console.WriteLine($"[{appt.StartDate}] {appt.Title}");
                                Console.WriteLine($"{appt.Description}");                                
                            }
                        }
                        break;

                    // Exit
                    case "5":
                        Console.WriteLine("Bye!");
                        return;

                    default:
                        Console.WriteLine("Please enter a valid option");
                        break;
                }

                Console.WriteLine();

            }

        }

    }

}
