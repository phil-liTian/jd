using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 电子印章核销 出参
    /// </summary>
    public class ElectronicSealUseModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 核销详情集合
        /// </summary>
        public List<ElectronicSealUse> UseInfoList { get; set; }
    }

    public class ElectronicSealUse
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 券规则ID
        /// </summary>
        public long CVRID { get; set; }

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
        /// 核销结果代码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 核销结果描述
        /// </summary>
        public string CodeMsg { get; set; }
    }
}
