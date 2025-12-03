using CSConferenceApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSConferenceApp.Repos
{
    static class Data
    {
        //Canadian Cities
        public static List<string> GetCanadianCities()
        {
            return new List<string> 
            { 
                "Montreal", "Laval", "Ottawa", "Vancouver", "Quebec City", "Calgary"
            };
        }

        public static List<string> GetAmericanCities()
        {
            return new List<string>
            {
                "Washington", "New York City","Atlanta", "Los Angeles", "Miami"
            };
        }

        public static List<string> GetWorldCities()
        {
            return new List<string>
            {
                "Damascus", "London", "Rome", "Madrid", "Paris", "Cairo", "Dubai"
            };
        }

        public static List<Visitor> GetVisitors()
        {
            return new List<Visitor>()
            {
                new Visitor(){Name = "Vasken", IsSpeaker = false, VisitorStatus = Status.Student, CheckInDate = DateTime.Now.AddDays(3)},
                new Visitor(){Name = "Abdul", IsSpeaker = true, VisitorStatus = Status.Student, CheckInDate = DateTime.Now.AddDays(5)},
                new Visitor(){Name = "Helen", IsSpeaker = true, VisitorStatus = Status.Teacher, CheckInDate = DateTime.Now.AddDays(1)},
                new Visitor(){Name = "Bill", IsSpeaker = true, VisitorStatus = Status.Professional, CheckInDate = DateTime.Now.AddDays(11)},
                new Visitor(){Name = "Sally", IsSpeaker = false, VisitorStatus = Status.Student, CheckInDate = DateTime.Now.AddDays(5)},
                new Visitor(){Name = "ELnara", IsSpeaker = true, VisitorStatus = Status.Student, CheckInDate = DateTime.Now.AddDays(7)},
            };
        }

    }
}
