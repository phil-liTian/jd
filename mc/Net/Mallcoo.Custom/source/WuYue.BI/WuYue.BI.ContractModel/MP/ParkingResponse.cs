using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using WuYue.BI.Enum;

namespace WuYue.BI.ContractModel.MP
{
    public class ParkingResponse : PageResponseModel<ParkingModel>
    {

    }

    public class GetParkInfoResponse : ResponseModel<ParkingModel> { }

    public class Location
    {
        public double Longitude { get; set; }

        public double Latitude { get; set; }
    }

    public class ParkingListModel
    {
        public long Count { get; set; }
        public List<ParkingModel> Items { get; set; }
    }

    public class ParkingModel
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
        /// 车场拼音
        /// </summary>
        public string ParkPinYin { get; set; }

        /// <summary>
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 中心坐标
        /// </summary>
        public Location Location { get; set; }

        /// <summary>
        /// 车场供应商
        /// </summary>
        public Supplier Supplier { get; set; }
        public string SupplierName { get; set; }

        /// <summary>
        /// 是否收费
        /// </summary>
        public bool IsFree { get; set; }

        /// <summary>
        /// 总车位数
        /// </summary>
        public int TotalCount { get; set; }

        /// <summary>
        /// 剩余车位数
        /// </summary>
        public int EmptyCount { get; set; }

        /// <summary>
        /// 进场车次
        /// </summary>
        public int InCount { get; set; }

        /// <summary>
        /// 出场车次
        /// </summary>
        public int OutCount { get; set; }
        /// <summary>
        /// 停车场缴费信息
        /// </summary>
        public string ParkingFeeInfo { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime UpdateTime { get; set; }
    }

    public class ParkTargetResponse : ResponseModel<List<ParkTargetModel>>
    {
        [DataMember(Name = "c")]
        public long Count { get; set; }
    }

    public class ParkTargetModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ids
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
        /// 车场名称
        /// </summary>
        public string ParkName { get; set; }

        /// <summary>
        /// 日期 yyyy-MM
        /// </summary>
        public string Date { get; set; }

        /// <summary>
        /// 指标
        /// </summary>
        public double Target { get; set; }

        public DateTime CreateTime { get; set; }

        public DateTime UpdateTime { get; set; } 
    }

    public class WYMallListResponse : ResponseModel<IEnumerable<WYMallListModel>>
    {

    }
    public class WYMallListModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }

        public string ParkPin { get; set; }
    }

    public class DownloadListResponse : PageResponseModel<DownloadListItemModel>
    {

    }
    public class DownloadListItemModel
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public string FileName { get; set; }
        public string CreateTime { get; set; }
        public string Creator { get; set; }
        public string FileCreateTime { get; set; }
        public string Status { get; set; }
    }
}
