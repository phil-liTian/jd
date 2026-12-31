using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Coupons
{
    /// <summary>
    /// 券同步任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponSyncTask : CouponSyncTask<CouponSyncTaskBaseFuncParam>
    {

    }
    /// <summary>
    /// 券同步任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponSyncTask<T> : LIDEntity
    {
        public string MallType { get; set; }
        /// <summary>
        /// 尝试次数
        /// </summary>
        public int TryNum { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 券使用状态
        /// </summary>
        public Mc.CouponCenter.Enum.UseCouponState UseCouponState { get; set; }
        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CouponRuleId { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }
        /// <summary>
        /// 券码 - 发券时仅第三方券码有
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string TraceId { get; set; }
        /// <summary>
        /// 调用同步方法的参数
        /// </summary>
        public T FuncParam { get; set; }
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

    }

    /// <summary>
    /// 券同步-第三方基础参数
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponSyncTaskBaseFuncParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 追踪ID
        /// </summary>
        public string TraceId { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public int Flag { get; set; }
        /// <summary>
        /// 券码
        /// </summary>
        public string Vcode { get; set; }
        /// <summary>
        /// 券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }
    }
}
