using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Raven.Rpc.IContractModel;

namespace Mc.Park.Service.ContractModel
{
    /// <summary>
    /// 优惠（享道出行）
    /// </summary>
    public class XDCXDiscountModel
    {
    }

    public class XDCXDiscountRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}_{UID}_{Mobile}";
        }
    }

    public class XDCXDiscountResponse : ResponseModel<XDCXDiscountModel>
    {

    }

    #region 优惠配置
    public class XDCXGetRightSetRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    /// <summary>
    /// 优惠配置
    /// </summary>
    public class XDCXRightSetModel
    {
        /// <summary>
        /// 抵扣金额（分）
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 过期时间 默认14天有效 包含当天
        /// </summary>
        public long ExpireDays { get; set; }

        /// <summary>
        /// 是否显示遮罩广告
        /// </summary>
        public bool IsShow { get; set; }

        /// <summary>
        /// 遮罩广告图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }
    }

    public class XDCXGetRightSetResponse : ResponseModel<XDCXRightSetModel>
    {
    }
    #endregion

    #region 

    public class XDCXCouponModel
    {
        public int userType { get; set; }
    }

    public class XDCXCouponResponse : ResponseModel<XDCXCouponModel>
    {

    }


    public class XDCXCofingInfoModel
    {
        public string MallName { get; set; }

        public string MallLogo { get; set; }

        public long MallID { get; set; }

        public string NewUserName { get; set; }

        public string NewUserDesc { get; set; }

        public string OldUserName { get; set; }

        public string OldUserDesc { get; set; }

        public string AppId { get; set; }

        public string Path { get; set; }
    }

    public class XDCXConfigResponse : ResponseModel<XDCXCofingInfoModel>
    {

    }

    #endregion

    #region

    public class XTrustmarketCouponModel
    {
        public string CouponName { get; set; }

        public string CouponId { get; set; }

        public string CouponBatchId { get; set; }
    }


    public class XTrustmarketCouponshipModel
    {
        public List<XTrustmarketCouponModel> list { get; set; }
    }

    public class XDCXTrustmarketCouponshipResponse : ResponseModel<XTrustmarketCouponshipModel>
    {

    }

    #endregion
}
