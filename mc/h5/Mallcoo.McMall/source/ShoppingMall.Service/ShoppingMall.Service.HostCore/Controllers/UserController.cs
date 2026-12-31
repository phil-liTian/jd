using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.User;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    public class UserController : BaseApiController
    {
        /// <summary>
        /// 根据用户Code 获取uid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("User/GetUserIDByCode")]
        public ResponseModel<GetUserIDByCodeModel> GetUserIDByCode(GetUserIDByCodeRequest request)
        {
            return UserInfoService.GetInstance.GetUserIDByCode(request);
        }
    }
}
