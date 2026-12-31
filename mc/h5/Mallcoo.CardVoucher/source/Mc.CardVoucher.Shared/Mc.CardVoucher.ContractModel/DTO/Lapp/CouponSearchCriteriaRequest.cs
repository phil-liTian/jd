using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Lapp
{
    /// <summary>
    /// 券详情收索条件
    /// </summary>
    public class CouponSearchCriteriaRequest : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 平台类型（领取平台）
        /// </summary>
        public OPType OPType { get; set; }

        /// <summary>
        /// 渠道ID
        /// </summary>
        public long PutInChannelID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 领取状态
        /// </summary>
        public ReceiveState ReceiveState { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public State State { get; set; }

        /// <summary>
        /// 创建时间[开始]
        /// </summary>
        public DateTime? CreateTimeBegin { get; set; }

        /// <summary>
        /// 创建时间[结束]
        /// </summary>
        public DateTime? CreateTimeEnd { get; set; }

        /// <summary>
        /// 核销时间[开始]
        /// </summary>
        public DateTime? OperatorTimeBegin { get; set; }

        /// <summary>
        /// 核销时间[结束]
        /// </summary>
        public DateTime? OperatorTimeEnd { get; set; }

        /// <summary>
        /// 删除时间[开始]
        /// </summary>
        public DateTime? DelTimeBegin { get; set; }

        /// <summary>
        /// 删除时间[结束]
        /// </summary>
        public DateTime? DelTimeEnd { get; set; }

        /// <summary>
        /// 过期时间[开始]
        /// </summary>
        public DateTime? VerdueTimeBegin { get; set; }

        /// <summary>
        /// 过期时间[结束]
        /// </summary>
        public DateTime? VerdueTimeEnd { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页最小ID[因为是倒序](首页则填写0)
        /// </summary>
        public long MinID { get; set; }

        /// <summary>
        /// 使用状态（单券状态）1：代表正常状态的券 2：代表非正常状态的券
        /// </summary>
        public int _UseState { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CouponSearchCriteriaRequest()
        {
            PageSize = 10;
            MinID = 0;
            _UseState = 0;
        }
    }
}
