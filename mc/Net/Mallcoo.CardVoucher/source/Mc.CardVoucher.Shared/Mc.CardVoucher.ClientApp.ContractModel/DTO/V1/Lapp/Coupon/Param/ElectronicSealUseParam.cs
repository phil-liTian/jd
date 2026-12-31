using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ClientApp.ContractModel.DTO.V1.Lapp.Coupon
{
    /// <summary>
    /// 电子印章核销 入参 
    /// </summary>
    public class ElectronicSealUseParam : LappBaseParam
    {
        /// <summary>
        /// LicenseID【必填】
        /// </summary>
        public string LicenseID { get; set; }

        /// <summary>
        /// 电子印章Token【必填】
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 用户UID【选填，有则传入，没有则不传】
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 业务【必填】
        /// </summary>
        public string Service { get; set; }

        /// <summary>
        /// 业务节点【必填】
        /// </summary>
        public string ServiceNode { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// 核销来源【若不传则认为是“电子印章”】
        /// </summary>
        public CouponChangeChannelV2 ChangeChannel { get; set; }

        /// <summary>
        /// 变更平台【必传】
        /// </summary>
        public int DataSource { get; set; }

        /// <summary>
        /// 核销详情集合【必传】
        /// </summary>
        public List<ElectronicSealUse_In> UseInfoList { get; set; }

        /// <summary>
        /// POS机编号【选填】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【选填】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【选填】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人【选填】
        /// </summary>
        public string ThirdOperator { get; set; }
    }

    public class ElectronicSealUse_In
    {
        /// <summary>
        /// 券码【必填】
        /// </summary>
        public string VCode { get; set; }
    }
}
