using Mc.CardVoucher.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.API.CouponsStateChange
{
    /// <summary>
    /// [取消核销接口]参数
    /// </summary>
    public class CancelVerificationParam : Raven.Rpc.IContractModel.RequestModel
    {
        /// <summary>
        /// 待撤销券集合[必填]
        /// </summary>
        public List<CouponInfo_CancelVerification_Param> CouponInfoList { get; set; }

        #region 新增配置

        /// <summary>
        /// 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
        /// </summary>
        public bool IsAllowCouponConfig { get; set; }

        #endregion

        /// <summary>
        /// 变更渠道[必填]
        /// </summary>
        public CouponChangeChannel ChangeChannel { get; set; }

        /// <summary>
        /// 变更人ID[必填]
        /// </summary>
        public long ChangePeopleID { get; set; }

        /// <summary>
        /// 变更人[必填]
        /// </summary>
        public string ChangePeople { get; set; }

        /// <summary>
        /// 变更平台[必填]
        /// </summary>
        public CouponChangePlatform ChangePlatform { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CancelVerificationParam()
        {
            CouponInfoList = new List<CouponInfo_CancelVerification_Param>();
            IsAllowCouponConfig = false;
        }
    }
}
