using System;
using System.Collections.Generic;
using System.Linq;

namespace LibraryKhrapkoDD.Models
{
    public class PC_KhrapkoDD
    {
        public string Id { get; set; }
        public string Manufacturer_KhrapkoDD { get; set; }
        public string ProcessorType_KhrapkoDD { get; set; }
        public double ClockSpeed_KhrapkoDD { get; set; }
        public int RAM_KhrapkoDD { get; set; }
        public int HDD_KhrapkoDD { get; set; }
        public DateTime ReleaseDate_KhrapkoDD { get; set; }
        public string CompanyId_KhrapkoDD { get; set; }

        public PC_KhrapkoDD()
        {
            Id = Guid.NewGuid().ToString();
        }

        public override string ToString()
        {
            return $"{Manufacturer_KhrapkoDD} - {ProcessorType_KhrapkoDD} ({ClockSpeed_KhrapkoDD} GHz)";
        }
    }
    namespace ClassLibraryKhrapkoDD.Services
    {
        public class StatisticsService_KhrapkoDD
        {
            public static int CountPCs_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Count;
            }

            public static double AverageClockSpeed_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Any() ? pcs.Average(p => p.ClockSpeed_KhrapkoDD) : 0;
            }

            public static double AverageRAM_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Any() ? pcs.Average(p => p.RAM_KhrapkoDD) : 0;
            }

            public static double AverageHDD_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Any() ? pcs.Average(p => p.HDD_KhrapkoDD) : 0;
            }

            public static double MaxClockSpeed_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Any() ? pcs.Max(p => p.ClockSpeed_KhrapkoDD) : 0;
            }

            public static int MaxRAM_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Any() ? pcs.Max(p => p.RAM_KhrapkoDD) : 0;
            }

            public static double MinClockSpeed_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.Any() ? pcs.Min(p => p.ClockSpeed_KhrapkoDD) : 0;
            }

            public static Dictionary<string, int> CountByManufacturer_KhrapkoDD(List<PC_KhrapkoDD> pcs)
            {
                return pcs.GroupBy(p => p.Manufacturer_KhrapkoDD)
                         .ToDictionary(g => g.Key, g => g.Count());
            }

            public static Dictionary<string, int> CountByCompany_KhrapkoDD(List<PC_KhrapkoDD> pcs, List<Company_KhrapkoDD> companies)
            {
                var result = new Dictionary<string, int>();
                foreach (var company in companies)
                {
                    int count = pcs.Count(p => p.CompanyId_KhrapkoDD == company.Id);
                    if (count > 0)
                        result[company.Name_KhrapkoDD] = count;
                }
                return result;
            }
        }
    }
}

