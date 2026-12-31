
using Mc.ClientUser.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Net.Http;

namespace Mc.Face.Service.Client
{
    public partial class APIClient
    {
        #region GetUserIDByFace
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserIDByFaceResponse> GetUserIDByFaceAsync(GetUserIDByFaceRequest request)
        {
            var res =await _client.PostAsync<GetUserIDByFaceRequest, GetUserIDByFaceResponse>(APIUrl.GetUserIDByFace, request);
            return res;
        }
        #endregion
        #region BindUserFaceByMoible
        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<BindUserFaceByMobileResponse> BindUserFaceByMobileAsync(BindUserFaceByMobileRequest request)
        {
            var res =await _client.PostAsync<BindUserFaceByMobileRequest, BindUserFaceByMobileResponse>(APIUrl.BindUserFaceByMobile, request);
            return res;
        }
        #endregion
        #region GetUserIDByFaceID
        /// <summary>
        /// 根据人脸ID(FaceID)获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetUserIDByFaceIDResponse> GetUserIDByFaceIDAsync(GetUserIDByFaceIDRequest request)
        {
            var res = await _client.PostAsync<GetUserIDByFaceIDRequest, GetUserIDByFaceIDResponse>(APIUrl.GetUserIDByFaceID,request);
            return res;
        }
        #endregion
        #region GetMallFaceByUserID
        /// <summary>
        /// 通过UserID获取商场人脸信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public async Task<GetMallFaceByUserIDResponse> GetMallFaceByUserIDAsync(GetMallFaceByUserIDRequest request)
        {
            var res =await _client.PostAsync<GetMallFaceByUserIDRequest, GetMallFaceByUserIDResponse>(APIUrl.GetMallFaceByUserID, request);
            return res;
        }
        #endregion
    }
}
