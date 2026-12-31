using ShoppingMall.Entity.Coupon;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class DiscountCouponReceiveDomain
    {
        public long Count { get; set; }

        public List<DiscountCouponReceiveDto> List { get; set; }

        public DiscountCouponReceiveDomain()
        {
            this.List = new List<DiscountCouponReceiveDto>();
        }

    }

    public class DiscountCouponReceiveDto
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 优惠券表ID
        /// </summary>
        public long DiscountCouponID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 券中心 投放记录Id
        /// </summary>
        public long BussID { get; set; }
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
        /// 限制列表
        /// </summary>
        public List<ReceiveLimit> ReceiveLimitList { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public DiscountCouponReceiveStatus ReceiveStatus { get; set; }

        /// <summary>
        /// 投放总量
        /// </summary>
        public long? ReceiveTotal { get; set; }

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
        public int Quantity { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int? Surplus { get; set; }

    }
}
