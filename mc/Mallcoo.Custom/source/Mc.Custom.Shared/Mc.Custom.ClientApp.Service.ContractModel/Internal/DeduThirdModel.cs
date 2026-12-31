using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Internal
{
    /// <summary>
    /// 查询第三方优惠
    /// </summary>
    public class ThirdPartyDiscountRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
    }


    public class ThirdPartyDiscountResponse: ResponseModel<ThirdPartyDiscountModel>
    {

    }

    /// <summary>
    /// 优惠实体
    /// </summary>
    public class ThirdPartyDiscountModel
    {
        /// <summary>
        /// 优惠ID
        /// </summary>
        public string DeduIds { get; set; }

        /// <summary>
        /// 支付数组
        /// </summary>
        public string Payments { get; set; }

        /// <summary>
        /// 优惠金额 （分）
        /// </summary>
        public double DeduAmount { get; set; }

        /// <summary>
        /// 优惠时长（分钟）
        /// </summary>
        public double DeduMinutes { get; set; }

        /// <summary>
        /// 优惠信息 限长20个汉字
        /// </summary>
        public string DeduInfo { get; set; }

        /// <summary>
        /// 提示信息
        /// </summary>
        public string Message { get; set; }

        /// <summary>
        /// posid
        /// </summary>
        public string PosID { get; set; }
    }


    /// <summary>
    /// 核销
    /// </summary>
    public class VerifyThirdPartyDiscountRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 优惠ID
        /// </summary>
        public string DeduIds { get; set; }

        /// <summary>
        /// pos机
        /// </summary>
        public string PosID { get; set; }
    }


    public class GetOrAddThirdPartyDiscountRequest : RequestModel
    {
        /// <summary>
        /// 默认商场
        /// </summary>
        public long MallID { get; set; } = 10221;

        /// <summary>
        /// 流水号
        /// </summary>
        public string SerialNo { get; set; }
    }



    public class VerifyThirdPartyDiscountOfflineRequest : RequestModel
    {

        /// <summary>
        /// 优惠ID
        /// </summary>
        public string SerialNo { get; set; }
    }
}
