using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCoupon
{
    /// <summary>
    /// 根据第三方券码，批量获取其对应的券ID信息 入参
    /// </summary>
    public class GetTPVCodeInfoListParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第三方券码集合
        /// </summary>
        public List<string> VCodeList { get; set; }
    }
}
