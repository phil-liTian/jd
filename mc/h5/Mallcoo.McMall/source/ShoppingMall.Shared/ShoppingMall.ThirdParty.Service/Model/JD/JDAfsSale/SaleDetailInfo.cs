using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    ///根据服务单号查询服务单详情，入参
    /// </summary>
    public class SaleDetailInfoRequest : BaseRequest
    {
        /// <summary>
        ///  订单号
        /// </summary>
        public string serviceId { get; set; }

        public ClientInfo clientInfo { get; set; }

        public SaleDetailInfoRequest(long uid)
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
    /// 根据服务单号查询服务单详情，回参
    /// </summary>
    public class SaleDetailInfoResponse
    {
        /// <summary>
        /// 服务状态code 10：申请阶段 20：审核不通过 50：完成 60：取消
        /// </summary>
        public AfsServiceStep serviceType { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 审核备注
        /// </summary>
        public string approveNotes { get; set; }

        /// <summary>
        /// 是否可申请售后
        /// </summary>
        public bool services { get; set; }

        /// <summary>
        /// 售后类型code:10 退货
        /// </summary>
        public string service { get; set; }

        /// <summary>
        /// 售后类型
        /// </summary>
        public string serviceName { get; set; }

        /// <summary>
        /// 务单环节：申请阶段(10),审核不通过(20),客服审核(21),商家审核(22),京东收货(31),商家收货(32), 京东处理(33),商家处理(34), 用户确认(40),完成(50), 取消(60);
        /// </summary>
        public string serviceStep { get; set; }
        
        /// <summary>
        /// 服务步骤名称
        /// </summary>
        public string serviceStepName { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string skuName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public int serviceStepType { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public string applyDate { get; set; }

        /// <summary>
        /// 服务ID
        /// </summary>
        public string serviceId { get; set; }

        /// <summary>
        /// 规格ID
        /// </summary>
        public string skuId { get;set; }

        /// <summary>
        /// 是否可取消
        /// </summary>
        public bool cancel { get; set; }

    }
}
