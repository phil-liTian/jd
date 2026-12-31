using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.GIS
{
    
    /// <summary>
    /// 腾讯地址距离 回参
    /// </summary>
    public class DistanceResponse
    {
       public int status { get; set; }

        public string message { get; set; }

        public DistanceResult result { get; set; }

    }

    public class DistanceResult
    { 
       public List<Element> elements { get; set; }
    }

    public class Element
    {
        public From from { get; set; }

        public To to { get; set; }
        
        public decimal distance { get; set; }

        public decimal duration { get; set; }

    }

    public class From
    {
        public decimal lat { get; set; }

        public decimal lng { get; set; }
    }
    public class To
    {
        public decimal lat { get; set; }

        public decimal lng { get; set; }
    }

    
    
}
