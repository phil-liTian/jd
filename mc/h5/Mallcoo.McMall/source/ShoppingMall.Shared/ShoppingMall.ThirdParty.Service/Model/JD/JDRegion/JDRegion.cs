using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDRegion
{
    public class JDRegion
    {
        public bool IsValid { get; set; }

        public long ProvinceID { get; set; }

        public long CityID { get; set; }

        public long CountyID { get; set; }

        public long TownID { get; set; }

        public string ProvinceName{get;set;}

        public string CityName { get; set; }

        public string CountyName { get; set; }

        public string TownName { get; set; }

        public JDRegion()
        {
            IsValid = false;
        }
    }
}
