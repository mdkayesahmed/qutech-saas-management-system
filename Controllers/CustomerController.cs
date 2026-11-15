
using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using KayesAhmed_Lab2.Models;

namespace KayesAhmed_Lab2.Controllers
{
    public class CustomersController : Controller
    {
        public IActionResult Index()
        {
            var customers = new List<Customer>
            {
                new Customer
                {
                    CustomerId = 1,
                    FirstName = "Lionel",
                    LastName = "Naruto",
                    Email = "lionel@example.com",
                    PhoneNumber = "0412345678",
                    BusinessName = "ABC Technologies",
                    RegistrationDate = new DateTime(2026, 1, 15)
                },

                new Customer
                {
                    CustomerId = 2,
                    FirstName = "Monkey D",
                    LastName = "Ronaldo",
                    Email = "monkey@example.com",
                    PhoneNumber = "0423456789",
                    BusinessName = "XYZ Company",
                    RegistrationDate = new DateTime(2026, 2, 10)
                },

                new Customer
                {
                    CustomerId = 3,
                    FirstName = "Son",
                    LastName = "Ichigo",
                    Email = "son@example.com",
                    PhoneNumber = "0434567890",
                    BusinessName = "Tech Solutions",
                    RegistrationDate = new DateTime(2026, 3, 5)
                }
            };

            return View(customers);
        }
    }
}