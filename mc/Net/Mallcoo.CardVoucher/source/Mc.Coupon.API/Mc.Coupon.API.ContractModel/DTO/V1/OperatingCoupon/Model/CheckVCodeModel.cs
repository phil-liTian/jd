using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 校验VCode出参
    /// </summary>
    public class CheckVCodeModel
    {
        /// <summary>
        /// 券名称(标题)
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CardVoucherRuleID { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string Subtitle { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Desc { get; set; }


        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public VerificationType Verification { get; set; }

        /// <summary>
        /// 使用时段
        /// </summary>
        public string UsePartTime { get; set; }

        /// <summary>
        /// 客服电话
        /// </summary>
        public string ConsumerHotline { get; set; }

        /// <summary>
        /// 使用须知
        /// </summary>
        public string UseDesc { get; set; }

        /// <summary>
        /// 可被使用的券信息
        /// </summary>
        public List<CouponInfo_CheckVCode> CouponInfos { get; set; }

        /// <summary>
        /// 可使用店铺集合
        /// </summary>
        public List<ShopInfo_CheckVCode> ShopInfo { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CheckVCodeModel()
        {
            CouponInfos = new List<CouponInfo_CheckVCode>();
            ShopInfo = new List<ShopInfo_CheckVCode>();
        }
    }
}
