using Mc.Coupon.API.ClientCode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V2.OpenAPI
{
    /// <summary>
    /// 开放平台 批量核销卡券接口
    /// </summary>
    public class BatchUseCouponModel
    {
        /// <summary>
        /// 猫酷核销商户ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CRM商户编号
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号
        /// </summary>
        public string DevShopID { get; set; }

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
        /// 第三方核销人名称
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 核销详情集合
        /// </summary>
        public List<BatchUseCoupon_Out> UseInfoList { get; set; }
        
    }

    /// <summary>
    /// 批量核销卡券返回券明细Model
    /// </summary>
    public class BatchUseCoupon_Out
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }
        
        /// <summary>
        /// 核销结果代码
        /// </summary>
        public APIClientCode Code { get; set; }

        /// <summary>
        /// 核销结果描述
        /// </summary>
        public string CodeMsg { get; set; }
    }
}
