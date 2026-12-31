using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 填写发运信息，入参
    /// </summary>
    public class SaleSendRequest : BaseRequest
    {
        /// <summary>
        /// 服务单id
        /// </summary>
        public string serviceId { get; set; }

        /// <summary>
        /// 运费
        /// </summary>
        public decimal freight { get; set; }

        /// <summary>
        /// 快递公司
        /// </summary>
        public string expressCompany { get; set; }

        /// <summary>
        /// 发货日期
        /// </summary>
        public string deliverDate { get; set; }

        /// <summary>
        /// 申请日期
        /// </summary>
        public string applyDate { get; set; }

        /// <summary>
        /// 快递单号
        /// </summary>
        public string  expressCode{get;set;}
        
        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public SaleSendRequest()
        {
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
    /// 填写发运信息，回参
    /// </summary>
    public class SaleSendResponse
    {
        /// <summary>
        /// 是否可以售后
        /// </summary>
        public bool services { get; set; }

    }
}
