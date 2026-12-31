using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 提货券核销接口使用实体（猫管家）
    /// </summary>
    public class CouponModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        ///// <summary>
        ///// 券类型
        ///// </summary>
        //public QrCodeType Type { get; set; }

        /// <summary>
        /// 券类型（电商券类型写死为：mmallcoupon（对应90））
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 券类型名称
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 活动说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 券状态（-1：已使用；0：已过期；1：未使用）
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 是否过期
        /// </summary>
        public bool IsOutDate { get; set; }

        /// <summary>
        ///过期是否能核销
        /// </summary>
        public bool CanVerifyOutDate { get; set; }

        /// <summary>
        /// 生效时间
        /// </summary>
        public string EffectTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public string ExpireTime { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public string UsedTime { get; set; }

        /// <summary>
        /// 核销商户
        /// </summary>
        public string UsedMerchant { get; set; }

        /// <summary>
        /// 经办人（核销账户）
        /// </summary>
        public string Operator { get; set; }

        /// <summary>
        /// 是否有多张同类券
        /// </summary>
        public bool IsRelevant { get; set; }

        /// <summary>
        /// 相关数（同一用户，同一团购多张券）
        /// </summary>
        public long RelevantCount { get; set; }

        /// <summary>
        /// 核销成功数
        /// </summary>
        public long SuccessCount { get; set; }

        public CouponModel()
        {
            IsRelevant = false;
            RelevantCount = 0;
            SuccessCount = 0;
            //Type = "mmallcoupon";
            Type = 90;
            TypeName = "电商券";
        }
    }
}
