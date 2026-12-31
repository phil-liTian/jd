using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 更新导入明细
    /// </summary>
    public class UpdBCImportDetailQtyRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 批量下单单号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 记录Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 定制数量
        /// </summary>
        public int Quantity { get; set; }
    }

}
