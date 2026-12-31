using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.Taskz.Coupon
{
    /// <summary>
    /// 券过期通知DTO
    /// </summary>
    public class ExpireNotifyInfo
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 券ID【冗余，兼容老玩法】
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券平台类别（Mc.CouponCenter.Enum.PlatformType枚举）
        /// </summary>
        public int PlatformType { get; set; }

        /// <summary>
        /// 券投放渠道枚举
        /// </summary>
        public CouponChangeChannelV2 ChannelEnumValue { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 卡券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        #region 渠道ID相关
        /// <summary>
        /// 第三方ID【一级渠道ID】
        /// </summary>
        public string ThirdPartyID { get; set; }

        /// <summary>
        /// 第三方ID子项ID(比如优惠的奖励计划ID)【二级渠道ID】
        /// </summary>
        public string ThirdPartyItemID { get; set; }

        /// <summary>
        /// 事务ID【三级渠道ID】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【四级渠道ID】
        /// </summary>
        public string TraceID { get; set; }
        #endregion
    }
}
