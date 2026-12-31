using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.JiTuan;

namespace ShoppingMall.Slow.Task.Service.HostWeb.Controllers
{

    [Route("JiTuan")]
    public class JiTuanController : BaseController
    {

        /// <summary>
        /// 集团导入项目商品
        /// </summary>
        /// <param name="maxExecuteCount"></param>
        /// <returns></returns>
        [HttpPost("Import/product")]
        public JobResponse<string> ImportJob(int maxExecuteCount = 3) { 
        
            return JiTuanProductService.GetInstance.ImportJob(maxExecuteCount);
        }
    }
}
