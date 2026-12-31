using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Mall
{
    public class MallNameRequest:RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }


    #region GetMallLocation 商场位置信息
    /// <summary>
    /// 商场位置信息
    /// </summary>
    public class MallLocationModel
    {
        public int MallID { get; set; }
        public string MallName { get; set; }
        public string Address { get; set; }
        public string Province { get; set; }
        public int ProvinceID { get; set; }
        public string City { get; set; }
        public int CityID { get; set; }
        public string District { get; set; }
        public int DistrictID { get; set; }
        public string Telphone { get; set; }
        public MallLocation Location { get; set; }
    }

    public class MallLocation
    {
        public double longitude { get; set; }
        public double latitude { get; set; }
    }


    #endregion GetMallLocation 商场位置信息

}
