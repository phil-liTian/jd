using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 页面自定义组件
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomPageItem : BasePageItem
    {
        /// <summary>
        /// 组件名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 用途：0|适用于所有（首页及个人中心），1|首页，2|个人中心
        /// </summary>
        public int UsedForType { get; set; }
        public string Html { get; set; }
        public string Js { get; set; }
        public string Css { get; set; }

        public CustomPageItem()
        {
            PageAsse = PageAsse.Custom;
        }
    }
}
