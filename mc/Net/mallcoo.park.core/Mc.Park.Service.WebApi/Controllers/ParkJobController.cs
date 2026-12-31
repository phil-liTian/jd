using Mc.Mall.Code;
using Mc.Park.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Http;

namespace Mc.Park.Service.WebApi.Controllers
{
    /// <summary>
    /// 用于车场Job
    /// </summary>
    public class ParkJobController : BaseApiController
    {
        /// <summary>
        /// 日统计停车减免使用记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<Service.ContractModel.ResponseModel> StatisticShopReductionByDay()
        {
            ResponseModel result = new ResponseModel();
            await shopReductionTaskService.OrderNodeTask();
            return result;
        }



    }
}
