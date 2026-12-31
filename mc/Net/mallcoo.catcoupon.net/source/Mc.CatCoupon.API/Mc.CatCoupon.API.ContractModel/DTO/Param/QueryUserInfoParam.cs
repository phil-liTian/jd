using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel.DTO
{
    /// <summary>
    /// 猫管家发券-通过手机号码或者会员卡号查询用户信息
    /// </summary>
    public class QueryUserInfoParam : BaseParam
    {
        /// <summary>
        /// 商场ID【必传】
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 是否查询手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 手机号或者会员卡号
        /// </summary>
        public string CardNo { get; set; }
    }
}
