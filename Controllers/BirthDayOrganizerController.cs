using BirthDayWebOrganizer.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Policy;
using System.Web;
using System.Web.Mvc;
using System.Windows.Forms;

namespace BirthDayWebOrganizer.Controllers
{
    public class BirthDayOrganizerController : Controller
    {
        
        // GET: BirthDayOrganizer     
        public ActionResult Main()
        {
            return View();          
        }
        
        
        [HttpPost]
        public ActionResult BirthDayTable(string url)
        {
            BirthDayEntryListViewModel vm = new BirthDayEntryListViewModel();         
            vm.LoadTextFile(url);
              
            return PartialView(vm);
        }

        //[HttpPost]
        //public ActionResult BirthDayTable(string url, string firstName, string lastName, string birthDate)
        //{
        //    BirthDayEntryListViewModel vm = new BirthDayEntryListViewModel();
        //    vm.LoadTextFile(url);
        //    vm.BirthDayEntryList.Add(new BirthDayEntry(firstName, lastName, birthDate));
        //    return PartialView(vm);
        //}




    }
}