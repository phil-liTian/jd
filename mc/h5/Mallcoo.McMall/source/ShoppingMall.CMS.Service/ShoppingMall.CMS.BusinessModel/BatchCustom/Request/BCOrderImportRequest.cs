using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 批量定制单 导入
    /// </summary>
   public class BCOrderImportRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量定制单 单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 是否重新导入
        /// </summary>
        public bool IsReset { get; set; }
    }
}
