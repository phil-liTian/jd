using ShoppingMall.Enum.BatchCustom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 获取批量定制单导入记录
    /// </summary>
    public class GetBCImportDetailRequest:PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNo { get; set; }

        /// <summary>
        /// 生成定制单批次号
        /// </summary>
        public string CreateBatchNo { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public BCImportStatus ImportStatus { get; set; } 
    }
}
