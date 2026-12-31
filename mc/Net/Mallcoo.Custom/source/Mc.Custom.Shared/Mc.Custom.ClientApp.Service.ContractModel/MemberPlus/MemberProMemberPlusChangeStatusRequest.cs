using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MemberPlus
{
    /// <summary>
    /// 付费会员状态变更订阅处理
    /// </summary>
    public class MemberPlusChangeStatusRequest : MQ.MQBaseRequest<MemberPlusChangeStatusModel>
    {
    }
    /// <summary>
    /// 付费会员状态变更订阅处理
    /// </summary>
    public class MemberPlusChangeStatusModel : MQ.IMQMessageModel
    {
        /// <summary>
        /// 通知事物id（用来幂等性）
        /// </summary>
        public string RequestId { get; set; }
        /// <summary>
        /// 用户在猫酷系统内的这个商场下的唯一识别号
        /// </summary>
        public long Userid { get; set; }
        /// <summary>
        /// 商场在猫酷系统内的编号
        /// </summary>
        public long Mallid { get; set; }
        /// <summary>
        /// 变更类型（1购买、2续费、3冻结、4解冻、5到期、6激活、7即将过期）
        /// </summary>
        public int ChangeType { get; set; }
        /// <summary>
        /// 事件发生时间
        /// </summary>
        public DateTime EventTime { get; set; }
        /// <summary>
        /// 初次成为付费会员日期
        /// </summary>
        public DateTime FirstBuyTime { get; set; }
        /// <summary>
        /// 付费会员到期日期
        /// </summary>
        public DateTime ExpireTime { get; set; }
        /// <summary>
        /// 冻结/解冻备注
        /// </summary>
        public string Desc { get; set; }

        public long GetMallID()
        {
            return Mallid;
        }

        public long GetUID()
        {
            return Userid;
        }
    }
}
