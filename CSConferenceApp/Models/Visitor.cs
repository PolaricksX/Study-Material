using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSConferenceApp.Models
{
    class Visitor
    {
        //For this demo only
        public string Name { get; set; }
        public Status VisitorStatus { get; set; }
        public bool IsSpeaker { get; set; }
        public DateTime CheckInDate { get; set; }

        public override string ToString()
        {
            return $"{Name} - {VisitorStatus}";
        }

        public string CSVData
        {
            get
            {
                return $"{Name},{IsSpeaker},{CheckInDate},{VisitorStatus}";
            }

            set
            {
                //value: {Name},{IsSpeaker},{CheckInDate},{VisitorStatus}
                //        [0]    [1]         [2]            [3]
                const int NAME = 0 , SPEAKER = 1 , CHECKINDATE = 2, STATUS = 3 ;

                try
                {
                    string[] values = value.Split(',') ;

                    Name = values[NAME];
                    IsSpeaker = bool.Parse(values[SPEAKER]);
                    CheckInDate = DateTime.Parse(values[CHECKINDATE]);
                    VisitorStatus = (Status) Enum.Parse(typeof(Status), values[STATUS]);
                }
                catch (Exception ex)
                {
                    throw new Exception($"CSV Visitor data is invalid.\n{ex.Message}");
                }
            }
        }


    }

    public enum Status
    {
        Teacher, Student, Professional
    }

}
