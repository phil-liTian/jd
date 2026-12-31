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
    /// 对账单导出
    /// </summary>
    public class AccountStatementExportBusiness : ITaskExportBusiness
    {
        DownLoadType ITaskExportBusiness.GetDownLoadType()
        {
            return DownLoadType.AccountStatement;
        }

        async Task<JobResponse<string>> ITaskExportBusiness.Export(DownLoadTask task)
        {
            var result = await OrderBusiness.GetInstance.AccountStatementExportExcel(task);
            return JobResponse<string>.Create(null, (int)result.Code, result.Message);
        }
    }
}
