using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 通过券通知同步到第三方的错误记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponNotifySyncErrorRecord<TEntity> : LIDEntity
    {
        /// <summary>
        /// 通知类型 发券、核销、过期、作废
        /// </summary>
        public string NotifyType { get; set; }
        /// <summary>
        /// 券码 - 发券时仅第三方券码有
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 运行状态
        /// </summary>
        public bool IsRun { get; set; }
        /// <summary>
        /// 任务标识
        /// </summary>
        public string TaskGUID { get; set; }
        /// <summary>
        /// 上次尝试同步时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastSyncTime { get; set; }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 错误代码
        /// </summary>
        public int ErrorCode { get; set; }
        /// <summary>
        /// 错误信息
        /// </summary>
        public string ErrorMessage { get; set; }

        /// <summary>
        /// 尝试次数
        /// </summary>
        public int TryCount { get; set; }

        #region 券发放通知基础信息

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 卡券规则ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        ///// <summary>
        ///// 卡券类型
        ///// </summary>
        //public CouponCenter.Enum.CardVoucherType Type { get; set; }

        /// <summary>
        /// 券投放渠道枚举
        /// </summary>
        public CouponCenter.Enum.CouponChangeChannelV2 ChannelEnumValue { get; set; }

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

        #endregion

        /// <summary>
        /// 通知内容
        /// </summary>
        public TEntity NotifyData { get; set; }

    }
}
