using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Model.JD.OrderJDSend
{
    public class StoreDataSyncRequst : BaseRequest
    {
        public StoreSync storeSync { get; set; }

        public string pin { get; set; }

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

    public class StoreSync
    {
        /// <summary>
        /// 门店类型
        /// </summary>
        public string storeType { get; set; }

        /// <summary>
        /// 商家编码
        /// </summary>
        public string sourceVendorCode { get; set; }

        /// <summary>
        /// 商家名称
        /// </summary>
        public string sourceVendorName { get; set; }

        /// <summary>
        /// 门店编码
        /// </summary>
        public string sourceStoreCode { get; set; }

        /// <summary>
        /// 门店名称
        /// </summary>
        public string sourceStoreName { get; set; }

        public int addressType { get; set; }

        public string storeDetailAddress { get; set; }

        public string storeContact { get; set; }

        public string storeMobile { get; set; }

        public string storeLatitude { get; set; }

        public string storeLongitude { get; set; }

        public string coordinateType { get; set; }

        public int storeStatus { get; set; }
    }

    public class StoreDataSyncResponse
    {

    }
}
