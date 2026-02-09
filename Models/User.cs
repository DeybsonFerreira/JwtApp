using System;
using System.Collections.Generic;

namespace jwtApp.Models
{
    public class UserJwt
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Resource> Resources { get; set; }
    }

    public class Resource
    {
        public string Name { get; set; }
    }
}
