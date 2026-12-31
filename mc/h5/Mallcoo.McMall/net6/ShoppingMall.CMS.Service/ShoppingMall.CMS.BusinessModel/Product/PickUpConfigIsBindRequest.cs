using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 判断自提明细是否已绑定
    /// </summary>
    public class PickUpConfigIsBindRequest
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户自提配置ID
        /// </summary>
        public long PickUpConfigID { get; set; }
    }
}
