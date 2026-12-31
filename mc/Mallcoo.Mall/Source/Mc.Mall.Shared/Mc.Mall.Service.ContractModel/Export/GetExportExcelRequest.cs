using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.Export
{
    public class GetExportExcelRequest:RequestModel
    {
        /// <summary>
        /// 导出类型
        /// </summary>
        public int ExportExcelType { get; set; }
    }

    public class GetExportExcelRequest2 : RequestModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 导出类型
        /// </summary>
        public int ExportExcelType { get; set; }

    }

    public class GetExportExcelResponse : ResponseModel<ExportExcelModel>
    {

    }

    public class ExportExcelModel 
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 后台用户ID
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 导出任务类型
        /// </summary>
        public int ExportExcelType { get; set; }

        /// <summary>
        /// 查询条件
        /// </summary>
        public string FilterExp { get; set; }

        /// <summary>
        /// 下载地址
        /// </summary>
        public string DownloadUrl { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public ExportExcelStatus ExportExcelStatus { get; set; }

        /// <summary>
        /// 返回结果
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 创建日期
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 开始导出时间
        /// </summary>
        public DateTime ExportInTime { get; set; }

    }
}
