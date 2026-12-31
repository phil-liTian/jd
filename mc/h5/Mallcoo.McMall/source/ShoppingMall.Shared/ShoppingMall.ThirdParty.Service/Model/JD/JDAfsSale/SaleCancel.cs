using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 取消售后单，入参
    /// </summary>
    public class SaleCancelRequest : BaseRequest
    {
        /// <summary>
        /// 服务单Id
        /// </summary>
        public string serviceId { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public SaleCancelRequest(long uid)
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
    /// 取消售后单，回参
    /// </summary>
    public class SaleCancelResponse
    {
        /// <summary>
        /// 服务状态code 10：申请阶段 20：审核不通过 50：完成 60：取消
        /// </summary>
        public string serviceStep { get; set; }

        /// <summary>
        /// 服务状态
        /// </summary>
        public string serviceStepName { get; set; }

        /// <summary>
        /// 操作是否成功
        /// </summary>
        public bool services { get; set; }

    }
}
