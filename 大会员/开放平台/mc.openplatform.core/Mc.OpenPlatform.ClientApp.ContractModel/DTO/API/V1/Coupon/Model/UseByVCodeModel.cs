using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// [券核销接口]返回结果
    /// </summary>
    public class UseByVCodeModel
    {
        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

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
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// POS机ID【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人名称【第三方核销的时候传入的】
        /// </summary>
        public string ThirdOperator { get; set; }
    }
}
