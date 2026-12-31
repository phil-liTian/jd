using Mc.Custom.Enum.XTD;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Custom.MP.WebSite.Models.XTD
{
    /// <summary>
    /// 礼品
    /// </summary>
    public class GiftConfigModel
    {
        /// <summary>
        /// 功能按钮
        /// </summary>
        public List<IconItem> IconList { get; set; }
        /// <summary>
        /// 推荐位
        /// </summary>
        public List<ContentModel> FocusPhotoList { get; set; }
    }
    /// <summary>
    /// 内容
    /// </summary>
    public class ContentModel
    {
        /// <summary>
        /// 推荐位图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 推荐位图片
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 推荐位URL
        /// </summary>
        public string Url { get; set; }

    }

    public class IconItem: ContentModel
    {
        /// <summary>
        ///功能按钮ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 功能入口类型
        /// </summary>
        public GiftIconType Type { get; set; }
        /// <summary>
        /// 礼品的idlist
        /// </summary>
        public List<GiftModel> gifts { get; set; }

    }

    public class GiftModel 
    {
        /// <summary>
        /// id
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
    }

}