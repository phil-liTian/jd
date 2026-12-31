using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Point
{
    public class TradeRecordResponse : ResponseModel<TradeRecordModel>
    {

    }
    public class TradeRecordModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 小票交易编号
        /// </summary>
        public string TradeNo { get; set; }

        /// <summary>
        /// 小票类型 gg：购阿购 hd：海鼎
        /// </summary>
        public string BillType { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 商户
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 交易时间
        /// </summary>
        public DateTime TradeTime { get; set; }

        /// <summary>
        /// 小票流水号
        /// </summary>
        public string TicketNumber { get; set; }


        /// <summary>
        /// pos机编号
        /// </summary>
        public string PosID { get; set; }
        /// <summary>
        /// 积分数
        /// </summary>
        public double Bonus { get; set; }

    }
}
