using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.Entity
{
    /// <summary>
    /// 卡券系统配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CouponConfig : IEntity<string>
    {
        /// <summary>
        /// 自动增长列
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否启用微信券体系
        /// </summary>
        public bool IsWXCoupon { get; set; }

        /// <summary>
        /// 是否强制关注微信公众号(IsWXAttentionPublicNumber)
        /// </summary>
        public bool IsWXAPN { get; set; }

        /// <summary>
        /// 是否需要校验使用者手机
        /// </summary>
        public bool IsVerifyPhone { get; set; }


        #region 撤销核销

        /// <summary>
        /// 是否允许撤销核销
        /// </summary>
        public bool IsAllowCancelRecord { get; set; }

        /// <summary>
        /// 券核销之后多少小时之内能撤销核销（默认24小时）
        /// </summary>
        public int AllowRevokeHours { get; set; }

        /// <summary>
        /// 允许撤销核销次数（0代表无上限）
        /// </summary>
        public int AllowRevokeCount { get; set; }

        #endregion

        #region 增加长效二维码有效期

        /// <summary>
        /// 长效二维码
        /// </summary>
        public int LongDayQRCode { get; set; }

        #endregion 

        #region 口令核销

        /// <summary>
        /// 口令核销开启的券类型集合
        /// </summary>
        public List<int> TypeList { get; set; }

        #endregion

        #region 第三方卡券类型

        /// <summary>
        /// 第三方卡券类型 1. 猫酷券系统  2：集团券系统
        /// </summary>
        public int CouponSysType { get; set; }

        #endregion

        /// <summary>
        /// 是否需要审核商户券（true：需要审核：false或没有该字段：不需要审核）
        /// </summary>
        public bool IsAuditShopRule { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CouponConfig()
        {
            TypeList = new List<int>();
        }
    }
}
