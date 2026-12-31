using Mc.HF.ContractModels;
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
    [RoutePrefix("Third")]
    public class ThirdProductController : ApiController
    {
        /// <summary>
        /// 第三方商品导入
        /// </summary>
        /// <returns></returns>
        public async Task<JobResponse> Import()
        {
            var result = new JobResponse();
            JDProductImportTaskService service = new JDProductImportTaskService();
            await service.JDProductImport();
            return result;
        }

        /// <summary>
        /// 昂捷商品同步
        /// </summary>
        /// <returns></returns>
        public JobResponse RMISSync()
        {
            var result = new JobResponse();
            RMISSyncTaskService.GetInstance.StartJob();
            //todo

            return result;
        }

        /// <summary>
        /// 第三方商品导入(新)【公共层】
        /// </summary>
        /// <param name="source3TP">第三方商品渠道类型（ProductSource3TP枚举）</param>
        /// <returns></returns>
        [HttpPost]
        [Route("ImportProductPCL")]
        public async Task<JobResponse<string>> ImportProductPCL(int source3TP = 5)
        {
            return await ThridImportService.GetInstance.ImportProductByPCL(source3TP);
        }


        /// <summary>
        /// 第三方商品导入(新)【商场层】
        /// </summary>
        /// <param name="source3TP">第三方商品渠道类型（ProductSource3TP枚举）</param>
        /// <returns></returns>
        [HttpPost]
        [Route("ImportProductMall")]
        public async Task<JobResponse<string>> ImportProductMall(int source3TP)
        {
            return await ThridImportService.GetInstance.ImportProductByMall(source3TP);
        }
    }
}
