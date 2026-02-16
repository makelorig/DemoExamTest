using System;
using System.Collections.Generic;
using System.Text;

namespace ExamDemo1302.Models
{
    public enum Role
    {
        Admin,
        Manager,
        User

    }
    internal class Users
    {
        public Guid Id { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }



    }
}
