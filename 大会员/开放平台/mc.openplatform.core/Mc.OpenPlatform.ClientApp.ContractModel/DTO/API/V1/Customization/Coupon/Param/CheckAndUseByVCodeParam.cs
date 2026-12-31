using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Coupon.Param
{
    /// <summary>
    /// [券检查并核销接口]参数
    /// </summary>
    public class CheckAndUseByVCodeParam : BaseParam
    {
        /// <summary>
        /// 核销方 2：商场 3：商家
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 消费金额
        /// </summary>
        public double? Amount { get; set; }

        /// <summary>
        /// 猫酷核销商户ID【商户核销三选一】
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// CRM商户编号【商户核销三选一】
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号【商户核销三选一】
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// POS机编号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人【选填】【第三方核销的时候传入的】
        /// </summary>
        public string ThirdOperator { get; set; }
    }
}
