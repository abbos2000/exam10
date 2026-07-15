using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using exam10.Models;

namespace exam10.Interfaces
{
    public interface IJwtService
    {
             Task<string> GenerateToken(ApplicationUser user);
   
    }
}