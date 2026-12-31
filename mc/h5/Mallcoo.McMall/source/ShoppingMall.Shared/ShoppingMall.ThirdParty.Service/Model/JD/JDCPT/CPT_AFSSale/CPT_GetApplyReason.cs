using ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDCPT.CPT_AFSSale
{
    /// <summary>
    /// 获取售后申请原因列表API  入参
    /// </summary>
    public class CPT_GetApplyReasonRequest : BaseRequest
    {
        /// <summary>
        /// 协议参数（非必填字段建议传值，尤其是traceId要传请求唯一标识）
        /// </summary>
        public Protocol ctpProtocol { get; set; }

        /// <summary>
        /// 业务参数
        /// </summary>
        public ApplyReasonParam applyReasonParam { get; set; }

        public CPT_GetApplyReasonRequest()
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
    public class ApplyReasonParam
    {
        public string pin { get; set; }

        public long skuId { get; set; }

        public long orderId { get; set; }

        /// <summary>
        /// 售后服务类型id退货(10)，换货(20)
        /// </summary>
        public int afsType { get; set; }
    }

    /// <summary>
    ///获取售后申请原因列表API  回参
    /// </summary>
    public class CPT_GetApplyReasonResponse
    {
        /// <summary>
        /// 售后申请问题描述文字
        /// </summary>
        public string applyReasonName { get; set; }

        /// <summary>
        /// 售后申请原因ID
        /// </summary>
        public int applyReasonId { get; set; }

        /// <summary>
        /// 是否必须上传图片
        /// </summary>
        public bool needUploadPic { get; set; }
    }
}
