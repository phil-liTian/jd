using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend
{
    public class InboundOrderRequest : BaseRequest
    {
        /// <summary>
        /// 京东运单号
        /// </summary>
        public string waybillCode { get; set; }

        /// <summary>
        /// 操作人Id，外部商家调用传入-1
        /// </summary>
        public int operatorId { get; set; }

        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string operatorName { get; set; }
        
        /// <summary>
        /// 操作时间
        /// </summary>
        public string operateTime { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string remark { get; set; }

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

    public class InboundOrderResponse
    {
    }
}
