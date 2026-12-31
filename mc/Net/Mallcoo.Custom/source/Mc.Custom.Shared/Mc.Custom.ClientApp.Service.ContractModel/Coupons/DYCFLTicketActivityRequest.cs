using Mc.CouponCenter.Enum;
using Mc.Custom.ClientApp.Service.ContractModel.MQ;
using Mc.Custom.Entity;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    public class DYCFLTicketActivityRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        public long UID { get; set; }

        public string Timestamp { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},uid:{UID}";
        }
    }

    /// <summary>
    /// 券活动
    /// </summary>
    public class TicketActivityResponse : ResponseModel<TicketActivityModel>
    {
    }
    /// <summary>
    /// 券活动
    /// </summary>
    public class TicketActivityModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 解码后时间戳
        /// </summary>
        public string Timestamp { get; set; }


        /// <summary>
        /// 活动编码
        /// </summary>
        public string ActivityNo { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 奖励券列表
        /// </summary>
        public List<PutInCoupon> CouponRuleList { get; set; }


    }


}
