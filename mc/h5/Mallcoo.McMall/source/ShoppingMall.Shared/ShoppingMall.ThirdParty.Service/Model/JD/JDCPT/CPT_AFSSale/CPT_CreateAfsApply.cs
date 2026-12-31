using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale
{
    /// <summary>
    /// 售后服务单申请API  入参
    /// </summary>
    public class CPT_CreateAfsApplyRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public AfsApplyParam afsApplyParam { get; set; }

        public CPT_CreateAfsApplyRequest()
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
    /// 业务参数
    /// </summary>
    public class AfsApplyParam
    {
        public string pin { get; set; }

        public long orderId { get; set; }

        /// <summary>
        /// 售后申请问题描述文字
        /// </summary>
        public string applyReasonName { get; set; }

        /// <summary>
        /// 售后申请原因ID
        /// </summary>
        public int applyReasonId { get; set; }

        /// <summary>
        /// 渠道售后服务单申请单号
        /// </summary>
        public string channelAfsApplyId { get; set; }

        /// <summary>
        /// 用户期望的售后服务类型 10：退货 20：换货
        /// </summary>
        public int afsType { get; set; }

        /// <summary>
        /// 售后申请问题描述图片，多个时用逗号分隔
        /// </summary>
        public string questionPic { get; set; }

        /// <summary>
        /// 申请商品信息（京东商品编号skuId及skuId对应的数量信息）
        /// </summary>
        public CPT_SkuQuantity skuQuantity { get; set; }
    }

    /// <summary>
    /// 申请商品信息（京东商品编号skuId及skuId对应的数量信息）
    /// </summary>
    public class CPT_SkuQuantity
    {
        public long skuId { get; set; }

        public string skuName { get; set; }

        /// <summary>
        /// 退换货数量
        /// </summary>
        public int quantity { get; set; }

        /// <summary>
        /// 商品类型(10主品、20赠品)
        /// </summary>
        public int  afsDetailType{get;set;}
    }


    /// <summary>
    ///售后服务单申请API  回参
    /// </summary>
    public class CPT_CreateAfsApplyResponse
    {
        /// <summary>
        /// 渠道售后服务单申请单号
        /// </summary>
        public string channelAfsApplyId { get; set; }

        /// <summary>
        /// 京东售后服务单申请单号
        /// </summary>
        public long afsApplyId { get; set; }
    }
}
