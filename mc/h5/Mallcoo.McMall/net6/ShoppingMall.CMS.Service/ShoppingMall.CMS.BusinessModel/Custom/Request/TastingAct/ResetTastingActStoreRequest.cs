using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 重置酒局库存 接口入参
    /// </summary>
    public class ResetTastingActStoreRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 品鉴会活动ID
        /// </summary>
        public string TaID { get; set; }
    }
}
