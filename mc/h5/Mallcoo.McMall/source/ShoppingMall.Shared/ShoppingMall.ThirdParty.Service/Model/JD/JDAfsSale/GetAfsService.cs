using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///根据订单号查询服务单-可查询审核中的服务单，入参
    /// </summary>
    public class GetAfsServiceRequest : BaseRequest
    {
        /// <summary>
        ///  订单号
        /// </summary>
        public string orderNo { get; set; }

        public ClientInfo clientInfo { get; set; }

        public GetAfsServiceRequest(long uid)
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
    /// 根据订单号查询服务单-可查询审核中的服务单，回参
    /// </summary>
    public class GetAfsServiceResponse
    {
        /// <summary>
        /// 服务单号
        /// </summary>
        public string afsServiceId { get; set; }

        /// <summary>
        /// 服务类型码：退货(10)
        /// </summary>
        public string customerExpect { get; set; }

        /// <summary>
        /// 服务类型名称
        /// </summary>
        public string customerExpectName { get; set; }

        /// <summary>
        /// 服务单申请时间 格式为yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string afsApplyTime { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string wareName { get; set; }

        /// <summary>
        /// 服务单环节：申请阶段(10),审核不通过(20),客服审核(21),商家审核(22),京东收货(31),商家收货(32), 京东处理(33),商
        ///家处理(34), 用户确认(40),完成(50), 取消(60);
        /// </summary>
        public AfsServiceStep afsServiceStep { get; set; }

        /// <summary>
        /// 服务单环节名称
        /// </summary>
        public string afsServiceName { get; set; }

        /// <summary>
        /// 是否可取消
        /// </summary>
        public bool cancel { get; set; }

    }
}
