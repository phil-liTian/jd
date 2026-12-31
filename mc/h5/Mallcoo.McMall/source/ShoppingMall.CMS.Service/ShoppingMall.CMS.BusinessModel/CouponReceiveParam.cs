using ShoppingMall.Entity.Coupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class CouponReceiveParam
    {
        public long MallId { get; set; }
        /// <summary>
        /// 优惠券规则记录表ID
        /// </summary>
        public long DiccountCouponId { get; set; }
        /// <summary>
        /// 券中心券ID
        /// </summary>
        public long CouponId { get; set; }
        /// <summary>
        /// 投放记录Id
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 投放总量
        /// </summary>
        public int? Total { get; set; }

        /// <summary>
        /// 限制列表
        /// </summary>
        public List<ReceiveLimit> ReceiveLimitList { get; set; }
        /// <summary>
        /// 投放类型 1 新增 2 修改 3 删除
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 操作用户ID
        /// </summary>
        public long UserId { get; set; }
        /// <summary>
        /// 操作用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 剩余量
        /// </summary>
        public int? Surplus { get; set; }
    }
}
