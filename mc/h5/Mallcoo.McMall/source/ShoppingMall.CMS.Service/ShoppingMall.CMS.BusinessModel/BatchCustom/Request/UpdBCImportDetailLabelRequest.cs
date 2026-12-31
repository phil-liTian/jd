using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 更新酒标与酒标背景
    /// </summary>
    public class UpdBCImportDetailLabelRequest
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
        /// 定制酒标ID
        /// </summary>
        public long WineLabelID { get; set; }

        /// <summary>
        /// 酒标背景ID
        /// </summary>
        public long WineLabelBackID { get; set; }
    }
}
