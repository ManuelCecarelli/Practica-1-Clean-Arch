using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public class ApplicationDbContext
    {
        public List<User> Users { get; set; } = new List<User>()
        {
            new User()
            {
                Id = 1,
                Name = "Victoria",
                LastName = "Lopez",
                Email = "vickylopez@gmail.com",
                Password = "Password",
                CreationDate = DateTime.Now
            },
            new User()
            {
                Id = 2,
                Name = "Marcelo",
                LastName = "Lopez",
                Email = "marcelolopez@gmail.com",
                Password = "Password",
                CreationDate = DateTime.Now
            },
        };

        public void AddNewUser()
        {
            Users.Add(new User()
            {
                Id = 3,
                Name = "nuevo",
                LastName = "nuevo",
                Email = "nuevonuevo@gmail.com",
                Password = "Password",
                CreationDate = DateTime.Now
            });
        }
    }
}
