using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.MP.WebSite.Models
{
    /// <summary>
    /// 返回值
    /// </summary>
    public class MallSimpleViewModel
    {
        public long MallID { get; set; }
        public string MallName { get; set; }
    }

    /// <summary>
    /// 可选择的商场列表数据
    /// </summary>
    public class CanSelMallListModel
    {
        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 商场列表
        /// </summary>
        public List<MallSimpleViewModel> MallList { get; set; }
    }
}