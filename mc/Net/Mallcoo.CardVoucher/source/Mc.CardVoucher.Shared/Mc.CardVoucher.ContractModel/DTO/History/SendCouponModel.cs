using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 发券接口返回值
    /// </summary>
    public class SendCouponModel
    {
        /// <summary>
        /// 券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 二维码内容
        /// </summary>
        public string QrString { get; set; }
    }
}
