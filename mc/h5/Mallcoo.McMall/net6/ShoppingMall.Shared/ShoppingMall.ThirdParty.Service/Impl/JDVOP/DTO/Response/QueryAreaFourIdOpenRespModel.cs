using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.JDVOP.DTO.Response
{
    /// <summary>
    /// 地址转换model
    /// </summary>
    public class QueryAreaFourIdOpenRespModel
    {
        public long ProvinceId { get; set; }
        public string CountyName { get; set; }
        public long CityId { get; set; }
        public string TownName { get; set; }
        public string NationName { get; set; }
        public string CityName { get; set; }
        public long TownId { get; set; }
        public string ProvinceName { get; set; }
        public long CountyId { get; set; }
        public long NationId { get; set; }
    }
}
