using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.OperatingCoupon
{
    /// <summary>
    /// 券领取撤销检查【多BusinessID】 入参
    /// </summary>
    public class CheckCancelByBusinessIDsParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必填】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID【选填（填则查询此用户下的，不填则不分用户）】
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 事务ID【必填】
        /// </summary>
        public List<string> BussinessIDs { get; set; }
    }
}
