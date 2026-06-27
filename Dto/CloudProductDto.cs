using ECommerce.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Dto
{
    internal class CloudProductDto
    {
        public string CpuCores { get; set; }
        public int RamGb { get; set; }
        public int NetworkMbps { get; set; }
        public int MaxInstances { get; set; }
        public bool TemGpu { get; set; }
        public int StorageGb { get; set; }
        public decimal PrecoMensal { get; set; }
        public decimal PrecoAnual { get; set; }
        public string CodigoDeBarras { get; set; }
        public Regions Regiao { get; set; }
        public DateTime BackUp { get; set; }
    }
}
