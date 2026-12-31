using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 保存订单备注信息
    /// </summary>
    public class SaveOrderNoteRequest
    {
        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 备注信息
        /// </summary>
        public string Note { get; set; }
    }
}
