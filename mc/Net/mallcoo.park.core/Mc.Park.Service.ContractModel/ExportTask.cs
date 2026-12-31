using Mc.Park.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class ExportTask
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 文件名称
        /// </summary>
        public string FileName { get; set; }
        /// <summary>
        /// 下载次数
        /// </summary>
        public int DownLoadCount { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Author { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public ExportStatus ExportStatus { get; set; }

        /// <summary>
        /// 下载链接
        /// </summary>
        public string DownLoadUrl { get; set; }
    }

    public class TaskModel
    {
        public long total { get; set; }

        public List<ExportTask> list { get; set; }
    }

    public class ExportTaskRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 业务名称
        /// </summary>
        public string Business { get; set; }

        /// <summary>
        /// 导出状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 页码
        /// </summary>
        public int pageIndex { get; set; }
            
        /// <summary>
        /// 页数
        /// </summary>
        public int pageSize { get; set; }
        

        public string GetSearchKey()
        {
            return $"{MallID}_{Business}_{Status}";
        }
    }

    public class ExportTaskResponse : ResponseModel<TaskModel>
    {

    }
}
