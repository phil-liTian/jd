using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.User;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 用户
    /// </summary>
    [Route("[controller]")]
    public class UserController : BaseApiController
    {
        /// <summary>
        /// 根据用户Code 获取uid
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetUserIDByCode")]
        public ResponseModel<GetUserIDByCodeModel> GetUserIDByCode(GetUserIDByCodeRequest request)
        {
            return UserInfoService.GetInstance.GetUserIDByCode(request);
        }
    }
}
