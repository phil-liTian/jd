using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.PayCenter.MP.Models
{
    /// <summary>
    /// 分页查询支付渠道
    /// </summary>
    public class GetChannelInfoListRequest
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
    }
}