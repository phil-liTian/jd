using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据UID查询该用户所有指定的券
    /// </summary>
    public class CouponPageByUIDParam : BaseParam
    {
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券类型【选填（不填则默认传全部）】
        /// </summary>
        public CardVoucherType CardVoucherType { get; set; }

        /// <summary>
        /// 券使用状态【选填（不填则默认为待使用）】
        /// 备注：筛选券状态为正常，领取状态为已领取的券
        /// </summary>
        public UseCouponState UseCouponState { get; set; }

        /// <summary>
        /// 查询小于XX券ID的数据【必填】（首页则填写0）【分页查询这里传入的是上次请求返回结果中最小的那个券ID即可】
        /// </summary>
        public long MinID { get; set; }

        /// <summary>
        /// 每页查询数量【选填（不传默认10条）】
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CouponPageByUIDParam()
        {
            //默认 全部分类
            CardVoucherType = CardVoucherType.None;
            //默认 未使用
            UseCouponState = UseCouponState.Normal;
            PageSize = 10;
        }
    }
}
