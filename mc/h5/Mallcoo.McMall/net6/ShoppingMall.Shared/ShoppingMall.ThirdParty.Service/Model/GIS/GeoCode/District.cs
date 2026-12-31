using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.GIS
{
    /// <summary>
    /// 腾讯行政区号 回参
    /// </summary>
    public class DistrictResponse
    {
       public int status { get; set; }

        public string message { get; set; }

        public string data_version { get; set; }

        public List<List<resultDTO>> result { get; set; }

    }

    public class resultDTO
    {
        public int id { get; set; }

        public string name { get; set; }

        public string fullname { get; set; }

        public Location location { get; set; }
    }
}
