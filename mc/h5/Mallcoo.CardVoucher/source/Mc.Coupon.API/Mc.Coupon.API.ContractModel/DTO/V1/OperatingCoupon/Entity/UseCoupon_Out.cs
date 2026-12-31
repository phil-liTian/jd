using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ClientCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 核销详情[券核销接口]【输出】
    /// </summary>
    public class UseCoupon_Out
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string CVRNo { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long UseShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string UseShopName { get; set; }

        /// <summary>
        /// 核销人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 核销人名称
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// POS机编号
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 订单金额
        /// </summary>
        public double? OrderAmount { get; set; }

        /// <summary>
        /// 核销结果代码
        /// </summary>
        public APIClientCode Code { get; set; }

        /// <summary>
        /// 核销结果描述
        /// </summary>
        public string CodeMsg { get; set; }

        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public UseCouponState UseState { get; set; }
    }
}
