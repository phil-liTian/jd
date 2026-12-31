using Mc.HF.ContractModels;
using ShoppingMall.CMS.Business.Coupon;
using ShoppingMall.Entity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Business.TaskExport.Impl
{
    public class CouponDetailExportBusiness: ITaskExportBusiness
    {
        DownLoadType ITaskExportBusiness.GetDownLoadType()
        {
            return DownLoadType.CouponDetailForDouyin;
        }

        async Task<JobResponse<string>> ITaskExportBusiness.Export(DownLoadTask task)
        {
            var result = await OrderCouponBusiness.GetInstance.CouponDetailExportExcel(task);
            return JobResponse<string>.Create(null, (int)result.Code, result.Message);
        }

    }
}
