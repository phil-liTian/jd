using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 滚动屏-焦点图-Entity
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FocusPhotos : BasePageItem
    {
        /// <summary>
        /// 滚屏集样式
        /// </summary>
        public PageFocusPhotoStyle? FocusPhotoStyle { get; set; }
        /// <summary>
        /// 最终是否全屏
        /// </summary>
        public bool IsFull { get; set; }
        /// <summary>
        /// 是否开启弧形
        /// </summary>
        public bool IsBow { get; set; }

        /// <summary>
        /// 活动集合
        /// </summary>
        public List<PhotoInfo> PhotoInfoList;
        /// <summary>
        /// 显示宽度
        /// </summary>
        public double DisplayWidth { get; set; }
        /// <summary>
        /// 显示高度
        /// </summary>
        public double DisplayHeight { get; set; }

        /// <summary>
        /// 商场名字
        /// </summary>
        public string MallName;

        /// <summary>
        /// 商户ID
        /// added by guojun at 20150108 针对商户自己也存在首页的使用
        /// </summary>
        public long? ShopID;

        /// <summary>
        /// 商户名字
        /// added by guojun at 20150108 针对商户自己也存在首页的使用
        /// </summary>
        public string ShopName;

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }

        /// <summary>
        /// 是否万象城回迁数据
        /// </summary>
        public bool IsWxcImport;

        /// <summary>
        /// 视频类型 
        /// </summary>
        public PageFocusVideoType VideoType { get; set; }

        /// <summary>
        /// 视频
        /// </summary>
        public string FocusVideo { get; set; }
        /// <summary>
        /// 视频封面图
        /// </summary>
        public string VideoCover { get; set; }

        /// <summary>
        ///CSS属性集，目前有图片圆角与描边。（在模板中，此为编辑项集）
        /// </summary>
        public List<PageBuild.Attribute> Attributes { get; set; }
        /// <summary>
        /// 是否有每日精选
        /// </summary>
        //public bool IsHaveChoiceness;
        /// <summary>
        /// 
        /// </summary>
        public FocusPhotos()
        {
            PageAsse = PageAsse.FocusPhotos;

            Status = Status.Normal;
            CreateTime = DateTime.Now;
            PhotoInfoList = new List<PhotoInfo>();
            //IsHaveChoiceness = true;
            IsWxcImport = false;
            DisplayHeight = 320;
            DisplayWidth = 750;
        }
    }

    /// <summary>
    /// 滚动屏图片信息(图片类型统一使用“Photo”类,不要使用此类型)
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PhotoInfo : ISysfunctionRes
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 封面图片
        /// </summary>
        public string Photo;
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }
        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
        public string Url { get; set; }
        public Enum.MSysfunctionList? TarOption { get; set; }


        /// <summary>
        /// 跳转后的页面类型
        /// </summary>
        public TargetPageType TargetPageType;

        /// <summary>
        /// 活动类型
        /// </summary>
        public ActivityType Type;

        /// <summary>
        /// 活动类型下属的分类ID
        /// </summary>
        public long CategoryID;

        /// <summary>
        /// 活动类型下属的分类名称
        /// </summary>
        public string CategoryName;

        /// <summary>
        /// 活动类型下属的分类ID(二级分类)
        /// </summary>
        public long SubCategoryID;

        /// <summary>
        /// 活动类型下属的分类名称(二级分类)
        /// </summary>
        public string SubCategoryName;

        /// <summary>
        /// 活动ID
        /// </summary>
        public long ActivityID;

        /// <summary>
        /// 活动名称
        /// </summary>
        public string ActivityName;



        /// <summary>
        /// 官网首页滚动屏图片
        /// </summary>
        public string PhotoForWeb;

        /// <summary>
        /// 开始时间
        /// add by fmf@20140402
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime;

        /// <summary>
        /// 结束时间
        /// add by fmf@20140402
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime;

        /// <summary>
        /// 简介
        /// add by fmf@20140402
        /// </summary>
        public string Content;

        /// <summary>
        /// 是否需要登录
        /// </summary>
        public bool NeedLogin;

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank;

        /// <summary>
        /// 下线时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? OffLineTime;

        /// <summary>
        /// 构造函数
        /// </summary>
        public PhotoInfo()
        {
            TargetPageType = TargetPageType.Detail;
            Type = ActivityType.Activity;
            CategoryID = 0;
            CategoryName = string.Empty;
            ActivityID = 0;
            ActivityName = string.Empty;
            Photo = string.Empty;
            PhotoForWeb = string.Empty;
            Url = string.Empty;
            StartTime = null;
            EndTime = null;
            Content = string.Empty;
            NeedLogin = false;
            
        }
    }

}
