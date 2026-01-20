using LibraryKhrapkoDD;
using LibraryKhrapkoDD.Models;
using System.Collections.Generic;

namespace Project.V12.DataModels
{
    public class DataStore_KhrapkoDD
    {
        public List<PC_KhrapkoDD> PCs { get; set; }
        public List<Company_KhrapkoDD> Companies { get; set; }

        public DataStore_KhrapkoDD()
        {
            PCs = new List<PC_KhrapkoDD>();
            Companies = new List<Company_KhrapkoDD>();
        }
    }
}
