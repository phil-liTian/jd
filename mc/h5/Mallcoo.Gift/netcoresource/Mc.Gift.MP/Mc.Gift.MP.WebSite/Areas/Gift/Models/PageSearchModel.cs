using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Gift.MP.WebSite.Areas.Gift.Models
{
    /// <summary>
    /// 分页获取数据基类
    /// </summary>
    public class PageSearchModel
    {
        public string jsFunc { get; set; }
        public int pageIndex { get; set; } = 1;
        public int pageSize { get; set; } = 10;
    }
}