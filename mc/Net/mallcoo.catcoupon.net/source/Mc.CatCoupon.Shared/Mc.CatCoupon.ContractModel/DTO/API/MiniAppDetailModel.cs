using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.ContractModel
{
    /// <summary>
    /// 微信小程序详情模板
    /// </summary>
    public class MiniAppDetailModel
    {
        /// <summary>
        /// 小程序名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 小程序的版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 小程序主键ID
        /// </summary>
        public long MiniId { get; set; }
    }
}
