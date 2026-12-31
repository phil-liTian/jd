
using Mc.ClientUser.Service.ContractModel;
using Raven.Rpc.HttpProtocol;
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
        private static APIClient _instance = null;
        private RpcHttpClient _client;
        //private Func<string> tokenFunc;

        /// <summary>
        /// 获取实例
        /// </summary>
        public static APIClient GetInstance
        {
            get
            {
                if (_instance == null)
                {
                    throw new Exception("请先执行APIClient.Init初始化方法");
                }
                return _instance;
            }
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="client"></param>
        private APIClient(RpcHttpClient client)
        {
            _client = client;
            //_client.RequestContentDataHandler += APIClient_RequestContentDataHandler;

        }

        //private void APIClient_RequestContentDataHandler(ref object data)
        //{
        //    if (tokenFunc != null)
        //    {
        //        var reqModel = (data as RequestModel);
        //        if (reqModel != null)
        //        {
        //            reqModel.Header.Token = tokenFunc();
        //        }
        //    }
        //}

        /// <summary>
        /// 初始化
        /// </summary>
        /// <param name="client"></param>
        public static void Init(RpcHttpClient client)
        {
            _instance = new APIClient(client);
        }

        #region GetUserIDByFace
        /// <summary>
        /// 通过人脸获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserIDByFaceResponse GetUserIDByFace(GetUserIDByFaceRequest request)
        {
            var res = _client.Post<GetUserIDByFaceRequest, GetUserIDByFaceResponse>(APIUrl.GetUserIDByFace, request);
            return res;
        }
        #endregion
        #region BindUserFaceByMoible
        /// <summary>
        /// 根据手机号绑定人脸与用户关系
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public BindUserFaceByMobileResponse BindUserFaceByMobile(BindUserFaceByMobileRequest request)
        {
            var res = _client.Post<BindUserFaceByMobileRequest, BindUserFaceByMobileResponse>(APIUrl.BindUserFaceByMobile, request);
            return res;
        }
        #endregion

        #region GetUserIDByFaceID
        /// <summary>
        /// 通过人脸ID(FaceID)获取用户信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetUserIDByFaceIDResponse GetUserIDByFaceID(GetUserIDByFaceIDRequest request)
        {
            var res = _client.Post<GetUserIDByFaceIDRequest, GetUserIDByFaceIDResponse>(APIUrl.GetUserIDByFaceID, request);
            return res;
        }
        #endregion

        #region GetMallFaceByUserID
        /// <summary>
        /// 通过UserID获取商场人脸信息
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public GetMallFaceByUserIDResponse GetMallFaceByUserID(GetMallFaceByUserIDRequest request)
        {
            var res = _client.Post<GetMallFaceByUserIDRequest, GetMallFaceByUserIDResponse>(APIUrl.GetMallFaceByUserID, request);
            return res;
        }
        #endregion
    }
}
