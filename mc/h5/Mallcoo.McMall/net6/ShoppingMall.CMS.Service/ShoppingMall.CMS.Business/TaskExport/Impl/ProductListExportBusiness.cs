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
    /// 商品列表导出
    /// </summary>
    public class ProductListExportBusiness : ITaskExportBusiness
    {
        DownLoadType ITaskExportBusiness.GetDownLoadType()
        {
            return DownLoadType.ProductList;
        }

        async Task<JobResponse<string>> ITaskExportBusiness.Export(DownLoadTask task)
        {
            var result = await ProductBusiness.GetInstance.ProductExportExcel(task, BusinessConfig.SiteDoamin_Shopping_M);
            return JobResponse<string>.Create(null, (int)result.Code, result.Message);
        }
    }
}
