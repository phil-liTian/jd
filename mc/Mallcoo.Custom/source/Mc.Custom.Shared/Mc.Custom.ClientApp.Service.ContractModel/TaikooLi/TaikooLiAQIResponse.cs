using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.TaikooLi
{
    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAQIResponse : ResponseModel<List<TaikooLiAQIModel>>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAQIModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_temp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_humd { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_co2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_o3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_tvoc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_pm25 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_pm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string timestamp { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAQIGroupModel
    {
        /// <summary>
        /// 
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 商业区
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_temp { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_humd { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_co2 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_o3 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_tvoc { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_pm25 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string hour_pm10 { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string timestamp { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class TaikooLiAQIGroupResponse : ResponseModel<List<TaikooLiAQIGroupModel>>
    {

    }
}
