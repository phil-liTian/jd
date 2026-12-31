using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 确认售后，入参
    /// </summary>
    public class SaleConfirmRequest : BaseRequest
    {
        /// <summary>
        /// 服务单id
        /// </summary>
        public string serviceId { get; set; }

        /// <summary>
        /// 售后订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public SaleConfirmRequest(long uid)
        {
            var ServerInfo = Common.CommonUtil.GetLocalServerInfo();

            clientInfo = new ClientInfo()
            {
                userId = uid.ToString(),
                userIP = ServerInfo.Item2,
                serverName = ServerInfo.Item1,
                serverIP = ServerInfo.Item2,
            };
        }

        /// <summary>
        /// 入参检测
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
    /// 确认售后，回参
    /// </summary>
    public class SaleConfirmResponse
    {
        /// <summary>
        /// 当前服务状态10：申请阶段20：审核不通过50：完成 60：取消
        /// </summary>
        public string serviceStepEnum { get; set; }

        /// <summary>
        /// 服务状态
        /// </summary>
        public string serviceStep { get; set; }

        /// <summary>
        ///  操作是否成功
        /// </summary>
        public bool services { get; set; }

    }
}
