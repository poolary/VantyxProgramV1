using System;
using System.Collections.Generic;
using System.Text;

namespace ECommerce.Dto.Request
{
    internal class HostProductRequestDto
    {
        public int MaxWebsite { get; set; }
        public int MaxDatabase { get; set; }
        public bool HasFreeDomain { get; set; }
        public string ControlPanel { get; set; }
        public int LimiteVisitantesPorMes { get; set; }
        public int StorageGb { get; set; }
        public bool HasSsl { get; set; }
        public int MonthlyBandwidthGb { get; set; }
        public string VersaoDoPhp { get; set; }
    }
}
