using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.EBService.MpExportTacticCenter.ViewModel
{
    public class ProvinceCityAreaViewModel
    {
        public long? ProvinceID { get; set; }

        public long? CityID { get; set; }

        public long? DistrictsID { get; set; }

        public string Province { get; set; }

        public string City { get; set; }

        public string Districts { get; set; }
    }
}
