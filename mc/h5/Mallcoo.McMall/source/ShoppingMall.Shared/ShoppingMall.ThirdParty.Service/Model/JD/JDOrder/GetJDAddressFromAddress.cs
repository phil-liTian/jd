using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 地址详情转换京东地址编码接口 - 入参
    /// </summary>
    public class GetJDAddressFromAddressRequest : BaseRequest
    {
        /// <summary>
        /// 一级地址Id
        /// </summary>
        public string address { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public GetJDAddressFromAddressRequest(long uid)
        {
            var ServerInfo = Common.CommonUtil.GetLocalServerInfo();

            this.clientInfo = new ClientInfo()
            {
                userId = uid.ToString(),
                userIP = ServerInfo.Item2,
                serverName = ServerInfo.Item1,
                serverIP = ServerInfo.Item2,
            };
        }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (string.IsNullOrEmpty(address))
            {
                return false;
            }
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
    /// 地址详情转换京东地址编码接口 - 回参
    /// </summary>
    public class GetJDAddressFromAddressResponse
    {
        public long provinceId { get; set; }

        public long cityId { get; set; }
        
        public long countyId { get; set; }

        public long townId { get; set; }
    }
}
