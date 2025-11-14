using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace PetService.Models
{
    public class Height
    {
        public int id {get;set;}
        public string imperial {get;set;}
        public string metric {get;set;}
    }
}