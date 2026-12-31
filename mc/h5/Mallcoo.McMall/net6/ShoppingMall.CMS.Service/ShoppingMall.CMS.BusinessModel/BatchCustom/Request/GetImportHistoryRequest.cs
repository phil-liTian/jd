using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Request
{
    /// <summary>
    /// 导入记录
    /// </summary>
    public class GetImportHistoryRequest:PageBase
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
        /// 导出状态 1 成功  2 失败
        /// </summary>
        public int ImportStatus { get; set; }

        /// <summary>
        /// 查询开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 查询结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
