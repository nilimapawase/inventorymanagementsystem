using InvoiceSystemProject.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web;

namespace InvoiceSystemProject.Services
{
    public class CustomerService
    {
        Invoice_ModuleEntities1 db;
        public CustomerService()
        {
            db=new Invoice_ModuleEntities1();
        }

        public void AddOrUpdateCustomer(tblcustomer customer)
        {
            db.tblcustomers.AddOrUpdate(customer);
            db.SaveChanges();
        }
        public List<tblcustomer> GetAllCustomers()
        {
            return db.tblcustomers.ToList();
        }
        public tblcustomer GetCustomerById(int customer_id)
        {
            return db.tblcustomers.Find(customer_id);
        }

        public void DeleteCustomer(int customer_id)
        {
            tblcustomer c = db.tblcustomers.Find(customer_id);
            db.tblcustomers.Remove(c);
            db.SaveChanges();
        }
    }
}