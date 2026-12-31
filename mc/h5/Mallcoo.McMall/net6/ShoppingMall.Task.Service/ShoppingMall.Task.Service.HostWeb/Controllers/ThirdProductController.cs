using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService;
using ShoppingMall.Task.OrderService.ThridProduct;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 第三方商品相关
    /// </summary>
    [Route("Third")]
    public class ThirdProductController : ControllerBase
    {
        /// <summary>
        /// 第三方商品导入
        /// </summary>
        /// <returns></returns>
        [HttpPost("Import")]
        public async Task<JobResponse<string>> Import()
        {
            try
            {
                await JDProductImportTaskService.GetInstance.JDProductImport();
            }
            catch (Exception ex)
            {

                return JobResponse.Bad(ex.Message);
            }
            return JobResponse.Ok("执行成功");
        }

        ///// <summary>
        ///// 昂捷商品同步
        ///// </summary>
        ///// <returns></returns>
        //[HttpPost("RMISSync")]
        //public JobResponse<string> RMISSync()
        //{
        //    try
        //    {
        //        RMISSyncTaskService.GetInstance.StartJob();
        //    }
        //    catch (Exception ex)
        //    {

        //        return JobResponse.Bad(ex.Message);
        //    }
        //    return JobResponse.Ok("执行成功");
        //}

        /// <summary>
        /// 第三方商品导入(新)【公共层】
        /// </summary>
        /// <param name="source3TP">第三方商品渠道类型（ProductSource3TP枚举）</param>
        /// <returns></returns>
        [HttpPost("ImportProductPCL")]
        public async Task<JobResponse<string>> ImportProductPCL(int source3TP = 5)
        {
            return await ThridImportService.GetInstance.ImportProductByPCL(source3TP);
        }


        /// <summary>
        /// 第三方商品导入(新)【商场层】
        /// </summary>
        /// <param name="source3TP">第三方商品渠道类型（ProductSource3TP枚举）</param>
        /// <returns></returns>
        [HttpPost("ImportProductMall")]
        public async Task<JobResponse<string>> ImportProductMall(int source3TP)
        {
            return await ThridImportService.GetInstance.ImportProductByMall(source3TP);
        }
    }
}
