using customerform;
using customerform.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace MVCcustomer.Controllers
{
    public class TestController : Controller
    {


        customer cus = new customer();
        public ActionResult index()
        {
            List<customermodel> list = new List<customermodel>();
            list = cus.GetCustomermodels();
            return View(list);
        }

        public ActionResult getbyid(int id)
        {
            var results = cus.GetCustomermodels().Where(x => x.id == id).FirstOrDefault();
            return View(results);
        }
        public ActionResult create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult create(customermodel obj)
        {
            cus.insertcustomer(obj);
            return View(obj);
        }
        public ActionResult update(int id)
        {
            var results = cus.GetCustomermodels().Where(x => x.id == id).FirstOrDefault();
            return View(results);
        }
        [HttpPost]
        public ActionResult update(int id,customermodel obj2)
        {
            if (ModelState.IsValid)
            {
                return RedirectToRoute("index");
                
                
            }
            cus.updatecustomer(obj2);
            return View(obj2);
        }











    }   }
    
       