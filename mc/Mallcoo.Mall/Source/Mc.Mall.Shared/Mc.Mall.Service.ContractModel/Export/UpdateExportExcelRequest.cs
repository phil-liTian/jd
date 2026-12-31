using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.Export
{
    public class UpdateExportExcelRequest : RequestModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportExcelStatus Status { get; set; }
        /// <summary>
        /// Url
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// Desc
        /// </summary>
        public string Desc { get; set; }
    }

    public class UpdateExportExcelResponse : ResponseModel
    {

    }
}
