using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.MBT
{
    public class MBTCouponListModel
    {
        /// <summary>
        /// 券名
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 到期时间
        /// </summary>
        public string date_valid { get; set; }
        /// <summary>
        /// 余额
        /// </summary>
        public double balance { get; set; }
        /// <summary>
        /// 券状态 (1可用|0不可用)
        /// </summary>
        public int status { get; set; }
    }
}
