using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.TGL
{
    /// <summary>
    /// 冰激凌博物馆售票定制配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TGLIceCreamMuseumConfig : LBaseMPEntity
    {
        /// <summary>
        /// 首页图片
        /// </summary>
        public string HomePagePicture { get; set; }
        /// <summary>
        /// 首页按钮
        /// </summary>
        public string HomePageButton { get; set; }
        /// <summary>
        /// 简介
        /// </summary>
        public string BriefIntroduction { get; set; }
        /// <summary>
        /// 活动
        /// </summary>
        public string ActivityCategoryID { get; set; }
        /// <summary>
        /// 活动分类名称
        /// </summary>
        public string ActivityCategoryName { get; set; }

        #region 
        /// <summary>
        /// banner图片
        /// </summary>
        public string BannerPicture { get; set; }
        /// <summary>
        /// banner链接
        /// </summary>
        public string BannerLink { get; set; }
        /// <summary>
        /// 介绍
        /// </summary>
        public string Introduce { get; set; }
        #endregion
    }
}
