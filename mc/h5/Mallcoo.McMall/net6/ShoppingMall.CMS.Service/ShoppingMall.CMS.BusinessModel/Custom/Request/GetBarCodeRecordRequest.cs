using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取条形码导出记录
    /// </summary>
    public class GetBarCodeRecordRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// skuID
        /// </summary>
        public string SkuID { get; set; }

        /// <summary>
        /// 当前批次
        /// </summary>
        public string Batch { get; set; }
    }
}
