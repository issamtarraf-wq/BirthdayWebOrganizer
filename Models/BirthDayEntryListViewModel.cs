using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Web;


namespace BirthDayWebOrganizer.Models
{
    public class BirthDayEntryListViewModel

    {
        public List<BirthDayEntry> BirthDayEntryList { get; set; }
        


        public void LoadTextFile(string url)
        {
            BirthDayEntryList = new List<BirthDayEntry>();

            List<string> fileLines = File.ReadAllLines(url).ToList();
            foreach(string line in fileLines)
            {
                string[] temp = line.Split(',');
                if (temp.Length > 0)
                {
                    BirthDayEntryList.Add(new BirthDayEntry(temp[0], temp[1], temp[2]));

                        //new datetime(
                        //convert.toint32(temp[2].substring(6, 9)),
                        //convert.toint32(temp[2].substring(3, 4)),
                        //convert.toint32(temp[2].substring(0, 1)))));
                }
            }           
        } 

        public void ListToTextFile(string url)
        {
            try
            {
                StreamWriter sw = new StreamWriter(url);
                foreach(BirthDayEntry entry in BirthDayEntryList)
                {
                    sw.WriteLine();
                }
                sw.Close();

            } catch (Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
        }

       

        public void DeleteBirthEntry(string first, string last)
        {
            foreach (BirthDayEntry entry in BirthDayEntryList)
            {
                if (entry.FirstName == first && entry.LastName == last)
                {
                    BirthDayEntryList.Remove(entry);
                }
            }
            
        }
    }
}