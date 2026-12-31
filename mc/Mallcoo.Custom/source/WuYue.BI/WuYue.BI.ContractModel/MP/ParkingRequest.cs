using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.ContractModel.MP
{
    public class GetParkRequest : RequestModel
    {
        public long ID { get; set; }
    }
    public class UpdateParkStatusRequest : RequestModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 1正常 0冻结 -1删除
        /// </summary>
        public int Status { get; set; }
    }

    public class AddParkRequest : RequestModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 车场ID
        /// </summary>
        public long ParkID { get; set; }

        /// <summary>
        /// 车场ParkCode
        /// </summary>
        public string ParkCode { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 车场拼音
        /// </summary>
        public string ParkPinYin { get; set; }

        /// <summary>
        /// 中心坐标
        /// </summary>
        public Location Location { get; set; }

        //public double Longitude { get; set; }
        //public double Latitude { get; set; }

        /// <summary>
        /// 车场供应商
        /// </summary>
        public Supplier Supplier { get; set; }

        /// <summary>
        /// 是否收费
        /// </summary>
        public bool IsFree { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }
    }

    public class ParkingRequest : PageRequestModel
    {
        /// <summary>
        /// 车场ID
        /// </summary>
        public long? ParkID { get; set; }

        /// <summary>
        /// 车场供应商
        /// </summary>
        public long? Supplier { get; set; }

        /// <summary>
        /// 是否收费
        /// </summary>
        public bool? IsFree { get; set; }
        public string Sort { get; set; }
        public string SortType { get; set; }
    }

    public class ParkTargetRequest : PageRequestModel
    {

    }

    public class AddParkTargetRequest : RequestModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ids
        /// </summary>
        public List<long> MallIDs { get; set; }

        /// <summary>
        /// 日期 yyyy-MM
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 指标
        /// </summary>
        public int Target { get; set; }
    }
}
