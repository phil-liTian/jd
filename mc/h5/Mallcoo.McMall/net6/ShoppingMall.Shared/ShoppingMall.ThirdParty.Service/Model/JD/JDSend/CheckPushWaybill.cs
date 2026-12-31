using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDSendCheck
{
    public class CheckPushWaybillRequest : BaseRequest
    {
        /// <summary>
        /// 收件人维度
        /// </summary>
        public decimal receiverLatitude { get; set; }

        /// <summary>
        /// 收件人经度
        /// </summary>
        public decimal receiverLongitude { get; set; }

        /// <summary>
        /// 收件人地址
        /// </summary>
        public string receiverAddress { get; set; }

        /// <summary>
        /// 下单时效性
        /// 1 1小时达 
        ///2 2小时达  
        ///3 3小时达  
        ///4 4小时达  
        ///5 5小时达  
        ///6 半日达  
        ///12 当日达  
        ///20045 45分钟 2开头分钟，45分钟
        /// </summary>
        public int agingType { get; set; }
        
        /// <summary>
        /// 门店类型
        /// </summary>
        public string shopType { get; set; }

        /// <summary>
        /// 来源平台商家编码
        /// </summary>
        public string originPlatformVendorCode { get; set; }

        /// <summary>
        /// 来源平台门店编码
        /// </summary>
        public string originPlatformShopCode { get; set; }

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

    public class CheckPushWaybillResponse
    {
        ///// <summary>
        ///// 结果编码
        ///// 0-成功 
        /////3:无可用承运商
        /////1：参数错误
        ///// </summary>
        //public int resultCode { get; set; }

        ///// <summary>
        ///// 提示信息
        ///// </summary>
        //public string resultMsg { get; set; }

        ///// <summary>
        ///// 
        ///// 不要根据该字段判
        ///// </summary>
        //public bool isSuccess { get; set; }

    }
}
