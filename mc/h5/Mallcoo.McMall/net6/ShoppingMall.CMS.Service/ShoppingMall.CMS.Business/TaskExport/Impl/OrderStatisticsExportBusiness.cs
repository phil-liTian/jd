using Mc.HF.ContractModels;
using ShoppingMall.CMS.Business.Report;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.TaskExport.Impl
{
    /// <summary>
    /// 订单统计导出
    /// </summary>
    public class OrderStatisticsExportBusiness : ITaskExportBusiness
    {
        DownLoadType ITaskExportBusiness.GetDownLoadType()
        {
            return DownLoadType.OrderStatistics;
        }

        async Task<JobResponse<string>> ITaskExportBusiness.Export(DownLoadTask task)
        {
            var result = await OrderStatisticsBusiness.GetInstance.OrderStatisticsExportExcel(task);
            return JobResponse<string>.Create(null, (int)result.Code, result.Message);
        }
    }
}
