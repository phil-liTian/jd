using Microsoft.AspNetCore.Mvc;
using ShoppingMall.ContractModel;
using ShoppingMall.ContractModel.ShoppingService.UserInfo;
using ShoppingMall.Service.HostCore.Filter;

namespace ShoppingMall.Service.HostCore.Controllers
{
    /// <summary>
    /// 用户信息
    /// </summary>
    [Route("[controller]")]
    [ValidateSign]
    public class UserInfoController : BaseApiController
    {
        /// <summary>
        /// 根据ID获取一条用户收货地址
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetOneByID")]
        public ResponseModel<UserAddressResponse> GetOneByID(UserAddressGetOneByIDRequest request)
        {
            return UserInfoService.GetInstance.GetOneByID(request);
        }

        /// <summary>
        /// 根据UID获取用户收货地址列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("GetListByUID")]
        public ResponseModel<UserAddressListResponse> GetListByUID(UserAddressGetListByUIDRequest request)
        {
            return UserInfoService.GetInstance.GetListByUID(request);
        }
    }
}
