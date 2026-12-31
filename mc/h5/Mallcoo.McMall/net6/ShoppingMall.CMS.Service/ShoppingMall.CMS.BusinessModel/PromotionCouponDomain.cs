using ShoppingMall.Entity.Coupon;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
   public  class PromotionCouponDomain
    {
        public long Count { get; set; }

        public List<PromotionCouponDto> List { get; set; }

        public PromotionCouponDomain()
        {
            this.List = new List<PromotionCouponDto>();
        }
    }

    public class PromotionCouponDto {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券类别 1 商场券 2 集团券
        /// </summary>
        public CouponCategoryEnum CouponCategory { get; set; }
        /// <summary>
        /// 券中心 券ID
        /// </summary>
        public long CouponID { get; set; }
        /// <summary>
        /// 券中心 券名称
        /// </summary>
        public string CouponName { get; set; }
        /// <summary>
        /// 券中心 券编号
        /// </summary>
        public string CouponCode { get; set; }
        /// <summary>
        /// 券中心 券类型
        /// </summary>
        public CouponType CouponType { get; set; }

        /// <summary>
        /// 限制列表
        /// </summary>
        public List<JoinLimit> JoinLimitList { get; set; }

        /// <summary>
        /// 是否支持叠加 默认false
        /// </summary>
        public bool IsFold { get; set; }

        /// <summary>
        /// 优惠券与满减是否支持叠加 true表示支持
        /// </summary>
        public bool CouponAndMoneyOff { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public DiscountCouponStatus DiscountCouponStatus { get; set; }

        /// <summary>
        /// 记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 券有效期时间 已拼接好
        /// </summary>
        public string ExpDateStr { get; set; }
        /// <summary>
        /// 商户
        /// </summary>
        public string BussinessStr { get; set; }
        /// <summary>
        /// 可用库存
        /// </summary>
        public int   Quantity { get; set; }

        /// <summary>
        /// 券适用商户
        /// </summary>
        public List<long> ShopIdList { get; set; }


        /// <summary>
        /// 是否支持适用商品
        /// </summary>
        public bool SupportProduct { get; set; }

        /// <summary>
        /// 商品sku 列表
        /// </summary>
        public List<PromotionCouponSkuItem> SkuList { get; set; }
    }

    public class PromotionCouponSkuItem {
        #region 商品
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品Code
        /// </summary>
        public string ProductCode { get; set; }

        /// <summary>
        /// 商品Name
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 商品图片原始url
        /// </summary>
        public string PhotoUrl { get; set; }


        /// <summary>
        /// 商品图片完整url
        /// </summary>
        public string PhotoFullUrl { get; set; }
        #endregion

        /// <summary>
        /// 商户名称
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 是否已失效
        /// </summary>
        public bool IsInvalid { get; set; }

        #region 规格

        /// <summary>
        /// 商品规格值
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string PropertyValueNames { get; set; }

        /// <summary>
        /// 规格库存
        /// </summary>
        public long StoreCount { get; set; }

        /// <summary>
        /// 销售价
        /// </summary>
        public decimal SumPrice { get; set; }

        #endregion

    }
}
