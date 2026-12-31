using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDOrder
{
    /// <summary>
    /// 查询服务单概要，入参
    /// </summary>
    public class SaleSelectRequest : BaseRequest
    {
        /// <summary>
        /// 售后订单号
        /// </summary>
        public string orderNo { get; set; }

        /// <summary>
        /// 需要的客户端信息
        /// </summary>
        public ClientInfo clientInfo { get; set; }

        public SaleSelectRequest()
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
    /// 查询服务单概要，回参
    /// </summary>
    public class SaleSelectResponse
    {
        /// <summary>
        /// 服务单Id
        /// </summary>
        public string serviceId { get; set; }

        /// <summary>
        /// 当前服务状态10：申请阶段20：审核不通过50：完成 60：取消
        /// </summary>
        public string serviceStepEnum { get; set; }

        /// <summary>
        /// 售后类型 10:退货
        /// </summary>
        public string serviceEnum { get; set; }

        /// <summary>
        /// 申请日期
        /// </summary>
        public string applyDate { get; set; }

        /// <summary>
        /// 售后商品名称
        /// </summary>
        public string skuName { get; set; }

        /// <summary>
        /// 售后商品id
        /// </summary>
        public string skuId { get; set; }

    }
}
