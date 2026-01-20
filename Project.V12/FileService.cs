using LibraryKhrapkoDD;
using LibraryKhrapkoDD.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Project.V12.Services
{
    public class FileService_KhrapkoDD
    {
        public List<PC_KhrapkoDD> LoadPCsFromCSV_KhrapkoDD(string filePath)
        {
            var pcs = new List<PC_KhrapkoDD>();

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1)) // Пропускаем заголовок
            {
                var values = line.Split(';');
                if (values.Length >= 7)
                {
                    var pc = new PC_KhrapkoDD
                    {
                        Manufacturer_KhrapkoDD = values[0],
                        ProcessorType_KhrapkoDD = values[1],
                        ClockSpeed_KhrapkoDD = double.Parse(values[2], CultureInfo.InvariantCulture),
                        RAM_KhrapkoDD = int.Parse(values[3]),
                        HDD_KhrapkoDD = int.Parse(values[4]),
                        ReleaseDate_KhrapkoDD = DateTime.Parse(values[5]),
                        CompanyId_KhrapkoDD = values[6]
                    };
                    pcs.Add(pc);
                }
            }

            return pcs;
        }

        public void SavePCsToCSV_KhrapkoDD(List<PC_KhrapkoDD> pcs, string filePath)
        {
            var lines = new List<string>
            {
                "Manufacturer;ProcessorType;ClockSpeed;RAM;HDD;ReleaseDate;CompanyId"
            };

            foreach (var pc in pcs)
            {
                lines.Add($"{pc.Manufacturer_KhrapkoDD};{pc.ProcessorType_KhrapkoDD};{pc.ClockSpeed_KhrapkoDD.ToString(CultureInfo.InvariantCulture)};{pc.RAM_KhrapkoDD};{pc.HDD_KhrapkoDD};{pc.ReleaseDate_KhrapkoDD:yyyy-MM-dd};{pc.CompanyId_KhrapkoDD}");
            }

            File.WriteAllLines(filePath, lines);
        }

        public List<Company_KhrapkoDD> LoadCompaniesFromCSV_KhrapkoDD(string filePath)
        {
            var companies = new List<Company_KhrapkoDD>();

            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines.Skip(1))
            {
                var values = line.Split(';');
                if (values.Length >= 4)
                {
                    var company = new Company_KhrapkoDD
                    {
                        Name_KhrapkoDD = values[0],
                        Address_KhrapkoDD = values[1],
                        Phone_KhrapkoDD = values[2],
                        Notes_KhrapkoDD = values[3]
                    };
                    companies.Add(company);
                }
            }

            return companies;
        }

        public void SaveCompaniesToCSV_KhrapkoDD(List<Company_KhrapkoDD> companies, string filePath)
        {
            var lines = new List<string>
            {
                "Name;Address;Phone;Notes"
            };

            foreach (var company in companies)
            {
                lines.Add($"{company.Name_KhrapkoDD};{company.Address_KhrapkoDD};{company.Phone_KhrapkoDD};{company.Notes_KhrapkoDD}");
            }

            File.WriteAllLines(filePath, lines);
        }
    }
}