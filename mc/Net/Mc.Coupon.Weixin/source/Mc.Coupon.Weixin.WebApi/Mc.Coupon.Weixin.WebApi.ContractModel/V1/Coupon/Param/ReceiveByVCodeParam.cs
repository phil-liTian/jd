using System.Collections.Generic;

namespace Mc.Coupon.Weixin.WebApi.ContractModel.V1.Coupon
{
    /// <summary>
    /// 根据券码领取指定券
    /// </summary>
    public class ReceiveByVCodeParam : BaseParam
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 券码集合
        /// </summary>
        public List<string> VCodeList { get; set; }
    }
}
