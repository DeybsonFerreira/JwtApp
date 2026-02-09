using jwtApp.Models;
using System;
using System.Collections.Generic;

namespace jwtApp.Services
{
    public static class LoginServiceFakeData
    {
        public static UserJwt FilterLogin(LoginRequest login)
        {
            if (login.Username.Equals("admin", StringComparison.CurrentCultureIgnoreCase) &&
                login.Password.Equals("admin", StringComparison.CurrentCultureIgnoreCase))
            {
                return new UserJwt
                {
                    Id = Guid.NewGuid(),
                    Name = "Sistema 7Edu",
                    Email = "7edu@educ.com.br",
                    Resources = new List<Resource>()
                    {
                        new()  { Name = "Educational_APP" },
                        new() { Name = "Financial_APP" },
                    }
                };
            }
            return null;

        }
    }
}
