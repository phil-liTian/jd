using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    /// <summary>
    /// 三亚国际免税城
    /// </summary>
    public class SYGJMSCCouponRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 身份证号
        /// </summary>
        public string IDNumber { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public long CouponCode { get; set; }

        /// <summary>
        /// 序列号
        /// </summary>
        public string SeqNumber { get; set; }

        /// <summary>
        /// 0:失败；1：成功
        /// </summary>
        public string RetFlag { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }
    }

    public class SYGJMSCCouponCountResponse : ResponseModel<SYGJMSCCouponCountModel>
    {
    }
    public class SYGJMSCCouponCountModel
    {
        public string coupon_count { get; set; }
        public string seq_num { get; set; }
        public string ticket_flag { get; set; }
        public string tel_num { get; set; }
    }

    public class SYGJMSCCouponCheckResponse : ResponseModel
    {
    }

}
