using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Models
{
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public DateTime CreationDate { get; set; }

        public static UserDto CreateDto(User user)
        {
            UserDto dto = new UserDto()
            {
                Id = user.Id,
                FullName = $"{user.Name} {user.LastName}",
                Email = user.Email,
                CreationDate = user.CreationDate,
            };

            return dto;
        }

        public static List<UserDto> CreateList(List<User> userList)
        {
            List<UserDto> dtoList = new List<UserDto>();

            foreach (User user in userList)
            {
                dtoList.Add(CreateDto(user));
            }

            return dtoList;
        }
    }
}
