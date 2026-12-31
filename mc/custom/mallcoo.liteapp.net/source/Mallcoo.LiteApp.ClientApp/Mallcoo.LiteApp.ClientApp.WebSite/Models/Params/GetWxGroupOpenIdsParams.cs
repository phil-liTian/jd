using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 获取集团商场公众号的openid
    /// </summary>
    public class GetWxGroupOpenIdsRequest : Raven.Rpc.IContractModel.RequestModel
    {
        public long MallId { get; set; }
    }
}