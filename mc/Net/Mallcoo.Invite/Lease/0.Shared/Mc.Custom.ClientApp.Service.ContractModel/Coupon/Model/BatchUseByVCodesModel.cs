using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    /// <summary>
    /// 批量核销接口 出参DTO
    /// </summary>
    public class BatchUseByVCodesModel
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

        /// <summary>
        /// 券核销明细
        /// </summary>
        public List<BatchUseByVCodes_Out> UseInfoList { get; set; }
    }
}
