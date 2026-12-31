using Mc.HF.ContractModels;
using ShoppingMall.Task.OrderService.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Task.Service.HostWeb.Controllers
{
    /// <summary>
    /// 用户相关
    /// </summary>
    [RoutePrefix("User")]
    public class UserController : BaseController
    {
        /// <summary>
        ///用户开卡事件订阅 
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("MallCard/Subscribe")]
        [RedisLock(expireTime: 60)]
        public JobResponse MallCardSubcribe()
        {
            var result = new JobResponse();
            try
            {
                InviteSubscribeService.GetInstance.MallCardSubcribe();
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }

            return result;
        }

        /// <summary>
        /// 用户注册事件订阅
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UserOpen/Subscribe")]
        [RedisLock(expireTime: 60)]
        public JobResponse UserOpenSubcribe()
        {
            var result = new JobResponse();
            try
            {
                var isTrue = InviteSubscribeService.GetInstance.UserOpenSubcribe();
                if (!isTrue)
                {
                    result.Code = -1;
                    result.Message = "订阅失败";
                }
            }
            catch (Exception ex)
            {
                result.Code = -1;
                result.Message = ex.ToString();
            }

            return result;
        }

        /// <summary>
        /// 用户注册事件订阅 - 分销员绑定
        /// </summary>
        /// <returns></returns>
        [HttpPost]
        [Route("UserRegister/ForDistribution")]
        public JobResponse<string> UserRegisterForDistribution()
        {
            return InviteSubscribeService.GetInstance.UserRegisterForDistribution();
        }
    }
}
