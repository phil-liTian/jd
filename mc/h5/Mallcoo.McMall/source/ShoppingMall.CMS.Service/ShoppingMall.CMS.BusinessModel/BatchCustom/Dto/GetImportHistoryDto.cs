using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.BatchCustom.Dto
{
    /// <summary>
    /// 批量订单 导入记录
    /// </summary>
    public class GetImportHistoryDto
    {
        /// <summary>
        /// 批量下单单号
        /// </summary>
        public string BCOrderNo { get; set; }

        /// <summary>
        /// 导出数量
        /// </summary>
        public int Qutity { get; set; }

        /// <summary>
        /// 导出状态 1 成功  2 失败
        /// </summary>
        public int ImportStatus { get; set; }


        /// <summary>
        /// 导入结果
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
    }
}
