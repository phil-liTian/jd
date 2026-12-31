using Mc.PayCenter.Enum;
using Mc.PayCenter.Protocol;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 查询进件已完结商户
    /// </summary>
    public class QueryFinishedMerchantRequest : PayPagerRequestModel
    {
        /// <summary>
        /// 进件大类
        /// </summary>
        public ApplyCategories ApplyCategories { get; set; }
        /// <summary>
        /// 搜索关键词
        /// </summary>
        public string KeyName { get; set; }

        public QueryFinishedMerchantRequest()
        {
            PageSize = 10;
            PageIndex = 1;
        }

    }
}