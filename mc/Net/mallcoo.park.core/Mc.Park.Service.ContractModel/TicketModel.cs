using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class TicketModel
    {
        public string ID { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string ShopNo { get; set; }
        public decimal Amount { get; set; }
        public string TradeNo { get; set; }
    }
    public class GetTicketRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }

        public long TradeNo { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{TradeNo}";
        }
    }

    public class GetTicketResponse : ResponseModel<TicketModel>
    {

    }
    public class AddTicketRequest : RequestModel
    {
        public long MallID { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string ShopNo { get; set; }
        public decimal Amount { get; set; }
        public string CashNo { get; set; }
        public string TradeNo { get; set; }
    }


    public class DZHuaRunCDModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 当日优惠上限类型
        /// 0为有上限，1为无上限
        /// </summary>
        public int DayTopType { get; set; }

        /// <summary>
        /// 当日优惠上限XXX分钟
        /// 0为无上限
        /// </summary>
        public int DayTopMin { get; set; }

        /// <summary>
        /// 非会员消费满XX元
        ///  DisountMinNotMember
        /// </summary>
        public int ConsumAmountNotMember { get; set; }

        /// <summary>
        /// 配合ConsumAmountNotMember使用
        /// 抵扣XX分钟优惠时长
        /// </summary>
        public int DisountMinNotMember { get; set; }

        public DZHuaRunCDModel()
        {
            MallID = 0;
            DayTopType = 1;
            DayTopMin = 0;
            ConsumAmountNotMember = 0;
            DisountMinNotMember = 0;
        }

    }

    public class GetDZHuaRunCDResponse : ResponseModel<DZHuaRunCDModel>
    {

    }

    public class GetDZHuaRunCDRequest : RequestModel
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }
}