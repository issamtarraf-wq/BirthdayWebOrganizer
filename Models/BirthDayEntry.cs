using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace BirthDayWebOrganizer.Models
{
    public class BirthDayEntry
    {
        public string ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string BirthDay { get; set; }



        public BirthDayEntry(string first, string last, string date)
        {
            FirstName = first;
            LastName = last;
            BirthDay = date;
        }
       
       


    }
}