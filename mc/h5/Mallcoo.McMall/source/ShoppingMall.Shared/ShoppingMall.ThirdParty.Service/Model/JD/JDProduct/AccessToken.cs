using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
   /// <summary>
   /// AccsssToken
   /// </summary>
    public class AccessTokenGetRequest : BaseRequest
    {
        public string grantType { get; set; }

        public string appId { get; set; }

        public string appSecret { get; set; }

        public string timestamp { get; set; }

        public string scope { get; set; }

        public string sign { get; set; }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }

    /// <summary>
    /// AccsssToken
    /// </summary>
    public class AccessTokenRefreshRequest : BaseRequest
    {
        /// <summary>
        /// 授权时获取的 refreshToken
        /// </summary>
        public string refreshToken { get; set; }

        public string appId { get; set; }

        public string appSecret { get; set; }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            return true;
        }

        /// <summary>
        /// 回参特殊处理
        /// </summary>
        /// <param name="JsonResponse"></param>
        /// <returns></returns>
        public override string DisposeResponseContent(string JsonResponse)
        {
            return JsonResponse;
        }
    }

    /// <summary>
    /// AccessToken - 回参
    /// </summary>
    public class AccessTokenResponse
    {
        public long uid { get; set; }

        public string accessToken { get; set; }

        public string refreshToken { get; set; }

        public string timestamp { get; set; }

        public string accessTokenExpireTime { get; set; }

        public string refreshTokenExpireTime { get; set; }
    }
}
