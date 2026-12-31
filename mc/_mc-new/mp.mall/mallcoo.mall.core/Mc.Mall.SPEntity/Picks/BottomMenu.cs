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
    /// 固底菜单
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BottomMenu : BasePageItem, ISysfunctionRes
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图片URL
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public int PhotoWidth { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public int PhotoHeight { get; set; }
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述
        /// </summary>
        public string ResDesc { get; set; }
        public string Url { get; set; }
        public Enum.MSysfunctionList? TarOption { get; set; }

        /// <summary>
        /// 列表项
        /// </summary>
        public List<BottomMenu> ItemList { get; set; }

        public BottomMenu()
        {
            PageAsse = PageAsse.BottomMenu;
        }
    }
}
