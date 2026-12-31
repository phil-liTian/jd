using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{

    /// <summary>
    /// 更新状态
    /// </summary>
    public class UpdWxMiniExpressConfigRequest
    {
        /// <summary>
        /// 配置ID
        /// </summary>
        public long ConfigID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get;set; }
    }
}
