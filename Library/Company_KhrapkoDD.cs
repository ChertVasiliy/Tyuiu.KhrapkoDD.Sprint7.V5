using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryKhrapkoDD.Models
{
    public class Company_KhrapkoDD
    {
        public string Id { get; set; }
        public string Name_KhrapkoDD { get; set; }
        public string Address_KhrapkoDD { get; set; }
        public string Phone_KhrapkoDD { get; set; }
        public string Notes_KhrapkoDD { get; set; }

        public Company_KhrapkoDD()
        {
            Id = Guid.NewGuid().ToString();
        }

        public override string ToString()
        {
            return Name_KhrapkoDD;
        }
    }
}
