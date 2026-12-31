using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel.DTO.MP.MPPutInCoupon
{
    /// <summary>
    /// 删除单个投放用户信息接口参数
    /// </summary>
    public class DeleteMPPutInCouponInfoByIDParam : BaseParam
    {
        /// <summary>
        /// 后台发券详情ID
        /// </summary>
        [Obsolete("没用，一个用户可能会对应多个发券详情ID")]
        public string MPPICIID { get; set; }

        /// <summary>
        /// 后他发券任务ID
        /// </summary>
        public long MPPICRID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 手机号码
        /// </summary>
        public string PhoneNumber { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNumber { get; set; }
    }
}
