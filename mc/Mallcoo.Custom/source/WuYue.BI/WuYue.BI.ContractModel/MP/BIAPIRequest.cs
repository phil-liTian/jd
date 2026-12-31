using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization;
using WuYue.BI.Enum;

namespace WuYue.BI.ContractModel.MP
{
    public class BaseBIAPIRequest : RequestModel
    {
        public List<long> MallIDs { get; set; }
        public string StartDate { get; set; }
        [IgnoreDataMember]
        public DateTime? StartDateTime
        {
            get
            {
                if (string.IsNullOrEmpty(StartDate))
                {
                    return null;
                }
                return DateTime.Parse(StartDate);
            }
        }
        public string EndDate { get; set; }
        [IgnoreDataMember]
        public DateTime? EndDateTime
        {
            get
            {
                if (string.IsNullOrEmpty(EndDate))
                {
                    return null;
                }
                return DateTime.Parse(EndDate);
            }
        }
        public string DateType { get; set; }
        public int PageSize { get; set; } = 0;
        public int PageIndex { get; set; } = 0;

        public BIRequestDateType GetBIDateType()
        {
            switch (DateType.ToLower())
            {
                case "week":
                    return BIRequestDateType.Week;
                case "month":
                    return BIRequestDateType.Month;
                case "year":
                    return BIRequestDateType.Year;
                default:
                    return BIRequestDateType.Day;
            }
        }
    }

    public class BIAPIByMallRequest : BaseBIAPIRequest
    {
        /// <summary>
        /// 按商场分组
        /// </summary>
        public bool IsGroupByMall { get; set; }
    }

    /// <summary>
    /// 营收统计
    /// </summary>
    public class RevenueStatisticsRequest : BIAPIByMallRequest
    {

    }
    /// <summary>
    /// 指标统计
    /// </summary>
    public class IndicatorStatisticsRequest : BaseBIAPIRequest
    {
    }

    public class RevenueStructureRequest : BIAPIByMallRequest
    {

    }

    public class RevenueOnlineAndOfflineRequest : BIAPIByMallRequest
    {

    }

    public class RevenueTemporaryParkingDetailRequest : BaseBIAPIRequest
    {
        public long? MallID { get; set; }
        public string OrderID { get; set; }
        public string PlateNo { get; set; }
        public string InTimeStart { get; set; }
        public string InTimeEnd { get; set; }
        public string OutTimeStart { get; set; }
        public string OutTimeEnd { get; set; }
        public string PayTimeStart { get; set; }
        public string PayTimeEnd { get; set; }
        public string PayType { get; set; }
        public string PayMethod { get; set; }
    }

    public class RevenueStableParkingDetailRequest : BaseBIAPIRequest
    {
        public long MallID { get; set; }
        public string OrderID { get; set; }
        public string PlateNo { get; set; }
        public string PayTimeStart { get; set; }
        public string PayTimeEnd { get; set; }
        public string OrderType { get; set; }
        public string PayMethod { get; set; }
    }

    public class ReportDayTemporaryRerequet : BaseBIAPIRequest
    {
    }
    public class ReportStableRerequet : BaseBIAPIRequest
    {
    }

    public class ParkingTimeRequest : BaseBIAPIRequest { }

    public class EntryLeaveRequest : BaseBIAPIRequest { }

    public class YesterdayOrderRequest : BaseBIAPIRequest { }

}
