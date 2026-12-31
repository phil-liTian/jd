using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.GIS
{

    /// <summary>
    /// 腾讯地址转经纬度 回参
    /// </summary>
    public class GeoCodeResponse
    {
       public int status { get; set; }

        public string message { get; set; }

        public GeoCodeResult result { get; set; }

    }

    public class GeoCodeResult
    {
        public Location location { get; set; }

        public Address_Components address_components { get; set; }

        public Ad_Info ad_info { get; set; }

        public decimal similarity { get; set; }
        
        public decimal deviation { get; set; }

        public decimal reliability { get; set; }

        public decimal level { get; set; }
    }

    public class Location
    {
        public decimal lat { get; set; }

        public decimal lng { get; set; }
    }

    public class Address_Components
    {
        public string province { get; set; }

        public string city { get; set; }

        public string district { get; set; }

        public string street { get; set; }

        public string street_number { get; set; }
    }

    public class Ad_Info
    {
        public string adcode { get; set; }
    }
}
