using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Coupon
{
    /// <summary>
    /// 用户信息实体-[多券领取接口]
    /// </summary>
    public class GetCoupon_UserInfo
    {
        /// <summary>
        /// 事务ID【非必传】
        /// </summary>
        public string BussinessID { get; set; }

        /// <summary>
        /// 追踪ID【必填】【不可重复】
        /// </summary>
        public string TraceID { get; set; }

        /// <summary>
        /// 投放ID【必填】
        /// </summary>
        public string PICMID { get; set; }

        /// <summary>
        /// 用户ID【三选一】
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 用户姓名【选填】
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 昵称【选填】
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 猫酷会员卡号【三选一】
        /// </summary>
        public string MallCardNo { get; set; }

        /// <summary>
        /// 手机号码【三选一】
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 国际电话区号【选填】
        /// </summary>
        public string InternationalMobileCode { get; set; }
    }
}
