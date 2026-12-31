using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 获取商品组接口入参
    /// </summary>
    public class FindWareGroupsRequest:BaseRequest
    {        
        /// <summary>
        /// 页码，默认1
        /// </summary>
        public int pageNo { get; set; }

        /// <summary>
        /// 分页大小，默认20，最大50
        /// </summary>
        public int pageSize { get; set; }

        public FindWareGroupsRequest()
        {
            pageNo = 1;
            pageSize = 20;
        }

        /// <summary>
        /// 参数检测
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
    /// 获取商品组接口回参
    /// </summary>
    public class FindWareGroupsResponse
    {  /// <summary>
       /// 商品组名称
       /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 商品组编码
        /// </summary>
        public string skuGroupCode { get; set; }

        /// <summary>
        /// 导入状态
        /// </summary>
        public ImportJDProductStatus ImportJDProductStatus { get; set; }
    }
}
