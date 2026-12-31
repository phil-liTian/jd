using Mc.Custom.ClientApp.Service.ContractModel.Coupon.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Param
{
    /// <summary>
    /// 批量核销接口 入参DTO
    /// </summary>
    public class BatchUseByVCodesParam : BaseParam
    {
        /// <summary>
        /// 核销方 2：商场 3：商家
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 本次消费总金额
        /// </summary>
        public double Amount { get; set; }
        public long ShopID { get; set; }
        public long UID { get; set; }
        public string Mobile { get; set; }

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
        /// 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }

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

        /// <summary>
        /// 券码信息集合
        /// </summary>
        public List<BatchUseByVCodes_In> UseInfoList { get; set; }
    }
}
