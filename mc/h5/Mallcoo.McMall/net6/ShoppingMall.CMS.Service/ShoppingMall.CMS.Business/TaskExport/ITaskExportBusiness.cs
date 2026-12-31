using Mc.HF.ContractModels;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.TaskExport
{
    /// <summary>
    /// Excel导出
    /// </summary>
    public interface ITaskExportBusiness
    {
        /// <summary>
        /// 获取支持的导出任务类型
        /// </summary>
        /// <returns></returns>
        DownLoadType GetDownLoadType();

        /// <summary>
        /// 导出
        /// </summary>
        /// <param name="task"></param>
        /// <returns></returns>
        Task<JobResponse<string>> Export(DownLoadTask task);
    }
}
