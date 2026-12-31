using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingMall.ThirdParty.Service.Model.JD.JDProduct
{
    /// <summary>
    /// 四级地址查询接口 - 入参
    /// </summary>
    public class TownQueryRequest : BaseRequest
    {
        /// <summary>
        /// 三级地址Id
        /// </summary>
        public int parentId { get; set; }

        /// <summary>
        /// 参数检测
        /// </summary>
        /// <returns></returns>
        public override bool InvalidParams()
        {
            if (parentId <= 0)
            {
                return false;
            }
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
    /// 四级地址查询接口 - 回参
    /// </summary>
    public class TownQueryResponse
    {
        public string name { get; set; }

        public int id { get; set; }
    }
}
