using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    /// 新天地礼品配置
    /// </summary>
    public class XTDGiftConfig : LBaseMPEntity
    {
        /// <summary>
        /// 功能按钮
        /// </summary>
        public List<IconItem> IconList { get; set; }
        /// <summary>
        /// 推荐位
        /// </summary>
        public List<FocusPhotoItem> FocusPhotoList { get; set; }
    }
    /// <summary>
    /// 功能
    /// </summary>
    public class IconItem:FocusPhotoItem
    {
        /// <summary>
        ///功能按钮ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 功能入口类型
        /// </summary>
        public GiftIconType Type { get;set; }
        /// <summary>
        /// 礼品的idlist
        /// </summary>
        public List<long> Ids { get; set; }
    
    }
    /// <summary>
    /// 轮播图
    /// </summary>
    public class FocusPhotoItem
    {

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 链接
        /// </summary>
        public string Url { get; set; }

    }
}
