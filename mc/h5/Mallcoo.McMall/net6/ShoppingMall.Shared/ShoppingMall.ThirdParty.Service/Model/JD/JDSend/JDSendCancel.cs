using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDSendCancel
{
    public class JDSendCancelRequest : BaseRequest
    {
        public string waybillCode { get; set; }

        public string vendorOrderCode { get; set; }

        public string operatorName { get; set; }

        public string operatorTime { get; set; }

        public int type { get; set; }

        public string vendorCode { get; set; }

        public string orderSource { get; set; }

        public int cancelReasonId { get; set; }

        public string cancelReasonTxt { get; set; }

        public int waybillType { get; set; }

        public string pin { get; set; }

        public JDSendCancelRequest()
        {
            operatorTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            type = 1;
            orderSource = "VA";
            waybillType = 5;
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

    public class JDSendCanceResponse
    {
       

    }
}
