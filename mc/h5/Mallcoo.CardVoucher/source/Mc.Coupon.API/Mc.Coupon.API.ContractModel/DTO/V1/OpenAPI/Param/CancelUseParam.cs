using Mc.CardVoucher.Enum;
using Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OpenAPI
{
    /// <summary>
    /// [撤销核销接口]参数
    /// </summary>
    public class CancelUseParam : BaseParam
    {
        /// <summary>
        /// 待撤销券集合[必填]
        /// </summary>
        public List<CouponInfo_CancelVerifiParam> CouponInfoList { get; set; }

        #region 新增配置

        /// <summary>
        /// 是否使用配置信息(内部部分接口需要撤销核销，不应用商场配置)默认false 不使用商场配置
        /// </summary>
        public bool IsAllowCouponConfig { get; set; }

        #endregion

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
        [Obsolete("接口内部已写好")]
        public CouponChangePlatform ChangePlatform { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public CancelUseParam()
        {
            CouponInfoList = new List<CouponInfo_CancelVerifiParam>();
            IsAllowCouponConfig = false;
        }
    }
}
