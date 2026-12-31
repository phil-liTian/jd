using ShoppingMall.ClientApp.ServiceModel.Custom.Request;
using ShoppingMall.ClientApp.ServiceModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using ShoppingMall.ClientApp.Service.Custom;
using ShoppingMall.ClientApp.ServiceModel.Custom.Response;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;

namespace ShoppingMall.ClientApp.Service.HostWeb.Controllers.Custom
{
    /// <summary>
    /// 用户信息相关
    /// </summary>
    [Route("[controller]/[action]")]
    public class ShoppingUserController : BaseApiController
    {

        /// <summary>
        /// 保存用户生日
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel SaveBrithDay(SaveUserBirthdayRequest request)
        {
            return ShoppingUserService.GetInstance.SaveBrithday(request, UID);
        }

        /// <summary>
        /// 获取用户信息
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken]
        public ResponseModel<GetShoppingUserModel> GetUserInfo(long mallId)
        {
            return ShoppingUserService.GetInstance.GetUserInfo(mallId, UID);
        }


        /// <summary>
        /// 分销用户身份校验
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Filters.CheckUserToken]
        public async Task<ResponseModel> CheckDrpUser(CheckDrpUserRequest request) {
            return await ShoppingUserService.GetInstance.CheckDrpUser(request, UID);
        }
    }
}
