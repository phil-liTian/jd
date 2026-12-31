using Mc.ClientUser.Service;
using Mc.ClientUser.Service.ContractModel;
using Microsoft.AspNetCore.Mvc;

namespace Mc.Face.Service.HostWeb.Controllers
{
    public class MallFaceController : BaseApiController
    {
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserIDByFaceResponse> GetUserIDByFace(GetUserIDByFaceRequest request)
        {
            return await MallFaceService.GetUserIDByFace(request);
        }

        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<BindUserFaceByMobileResponse> BindUserFaceByMobile(BindUserFaceByMobileRequest request)
        {
            return await MallFaceService.BindUserFaceByMobile(request);
        }

        /// <summary>
        /// 通过人脸ID(FaceID)获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetUserIDByFaceIDResponse> GetUserIDByFaceID(GetUserIDByFaceIDRequest request)
        {
            return await MallFaceService.GetUserIDByFaceID(request);
        }

        /// <summary>
        /// 通过UserID获取商场人脸信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        public async Task<GetMallFaceByUserIDResponse> GetMallFaceByUserID(GetMallFaceByUserIDRequest request)
        {
            return await MallFaceService.GetMallFaceByUserID(request);
        }
    }
}
