using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models.AccountConfig
{
    /// <summary>
    /// 获取支付宝小程序appId列表
    /// </summary>
    public class GetAliAppIdsResponse : ResponseModel<GetAliAppIdsModel>
    {
    }


    public class GetAliAppIdsModel
    {
        /// <summary>
        /// 
        /// </summary>
        public List<string> AppIds { get; set; }

    }
}