using Mc.HF.ContractModels;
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
    /// 订单列表导出
    /// </summary>
    public class OrderListExportBusiness : ITaskExportBusiness
    {
        DownLoadType ITaskExportBusiness.GetDownLoadType()
        {
            return DownLoadType.OrderList;
        }

        async Task<JobResponse<string>> ITaskExportBusiness.Export(DownLoadTask task)
        {
            var result = await OrderBusiness.GetInstance.OrderExportExcel(task);
            return JobResponse<string>.Create(null, (int)result.Code, result.Message);
        }
    }
}
