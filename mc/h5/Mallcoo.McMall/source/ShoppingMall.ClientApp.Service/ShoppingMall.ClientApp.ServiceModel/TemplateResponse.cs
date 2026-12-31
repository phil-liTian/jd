using Mallcoo.Lib.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class FocusPhotosList
    {
        public List<FocusPhotosSModel> PhotoList { get; set; }
    }


    public class FocusPhotosSModel
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 活动集合
        /// </summary>
        public List<FocusPhotosInfoSModel> PhotoInfoList { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }

        /// <summary>
        /// 商户名字
        /// </summary>
        public string ShopName { get; set; }
    }


    /// <summary>
    /// 滚动屏图片信息(图片类型统一使用“Photo”类,不要使用此类型)
    /// </summary>
    public class FocusPhotosInfoSModel
    {
        /// <summary>
        /// 跳转后的页面类型
        /// </summary>
        public TargetPageType TargetPageType { get; set; }

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActivityType Type { get; set; }

        /// <summary>
        /// 活动类型下属的分类ID
        /// </summary>
        public long CategoryID { get; set; }

        /// <summary>
        /// 活动类型下属的分类名称
        /// </summary>
        public string CategoryName { get; set; }

        /// <summary>
        /// 活动类型下属的分类ID(二级分类)
        /// </summary>
        public long SubCategoryID { get; set; }

        /// <summary>
        /// 活动类型下属的分类名称(二级分类)
        /// </summary>
        public string SubCategoryName { get; set; }

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID { get; set; }

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 官网首页滚动屏图片
        /// </summary>
        public string PhotoForWeb { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Content { get; set; }
    }
}
