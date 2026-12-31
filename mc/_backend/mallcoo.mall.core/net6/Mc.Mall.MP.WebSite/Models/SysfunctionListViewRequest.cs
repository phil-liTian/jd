using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.MP.WebSite.Models.PageV2;

namespace Mc.Mall.MP.WebSite.Models
{
    public class SysfunctionListViewRequest
    {
        public long MallID { get; set; }

        public MSysfunctionList Type { get; set; }

        public string Keyword { get; set; }

        public string JsFunc { get; set; }

        public long? CategoryId { get; set; }

        public int? DataType { get; set; }

        public int PageIndex { get; set; }

        public int PageSize { get; set; }

        public long? ShopID { get; set; }//商品详情商户Id

        public long? ChannelID { get; set; }//商品详情商品库Id

        public bool ShowHide { get; set; } = true; // 团购显示隐藏数据 默认显示

        public int WechatTotalCount { get; set; } = 0;

        public List<WechatCustomeModel> WechatCustomes { get; set; }

        public SysfunctionListViewRequest() {
            PageIndex = 1;
            PageSize = 10;
        }
    }
}