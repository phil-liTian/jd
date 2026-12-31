using Mc.HF.ContractModels;
using Microsoft.AspNetCore.Mvc;
using ShoppingMall.Task.OrderService.User;
using ShoppingMall.Task.Service.HostWeb.Filter;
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
    /// 邀请相关
    /// </summary>
    [Route("Invite")]
    public class InviteController : BaseController
    {

        /// <summary>
        ///邀请记录数据补充 
        /// </summary>
        /// <returns></returns>
        [HttpPost("Record/Replenish")]
        [RedisLock(expireTime: 60)]
        public async Task<JobResponse> Replenish()
        {
            var result= new JobResponse();
            try
            {
               return await InviteSubscribeService.GetInstance.RecordReplenish();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }
           
            return result;
        }

    }
}
