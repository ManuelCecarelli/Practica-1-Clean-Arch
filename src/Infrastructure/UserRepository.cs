using Domain.Entities;
using Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<User> GetAll()
        {
            //var context = new ApplicationDbContext();
            //context.Users;
            //return ApplicationDbContext.Users;
            _context.AddNewUser();
            return _context.Users;
        }
    }
}
