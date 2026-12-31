using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取指定商场的酒局活动配置接口 入参
    /// </summary>
    public class GetTastingActConfigRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会活动ID
        /// </summary>
        public string TacID { get; set; }
    }
}
