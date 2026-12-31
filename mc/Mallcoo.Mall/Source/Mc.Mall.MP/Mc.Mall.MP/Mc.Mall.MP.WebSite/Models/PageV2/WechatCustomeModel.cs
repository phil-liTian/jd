using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models.PageV2
{
    /// <summary>
    /// 企微客服查询返回数据
    /// </summary>
    public class WechatCustomeModel
    {
        public long id { get; set; }
        public int kfAttribute { get; set; }
        public int kfType { get; set; }
        public string name { get; set; }
        public string remark { get; set; }
        public List<int> scene { get; set; }
        public int shopId { get; set; }
        public string shopName { get; set; }
    }
}