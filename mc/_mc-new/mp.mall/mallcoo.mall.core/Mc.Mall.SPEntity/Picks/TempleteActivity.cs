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
    /// 首页活动模板（活动、团购、特卖、美食）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TempleteActivity : BasePageItem
    {
        /// <summary>
        ///自增主键
        /// </summary>
        //[BsonId]
        //public long ID { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 跳转图标
        /// </summary>
        public string IconMore { get; set; }

        /// <summary>
        /// 图标（宽）
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// 图标（长）
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        ///名称（主题）
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 跳转文字
        /// </summary>
        public string NameMore { get; set; }

        /// <summary>
        ///排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TempleteID { get; set; }

        /// <summary>
        ///模板名称
        /// </summary>
        public string TempleteName { get; set; }

        /// <summary>
        /// 是否显示"更多"(去掉)
        /// </summary>
        public bool IsDisplayMore { get; set; }

        /// <summary>
        /// 是否显示“Title”
        /// </summary>
        public bool IsDisplayTitle { get; set; }

        /// <summary>
        /// 目标也类型（现在只有列表）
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
        /// 活动集合
        /// </summary>
        public IList<ItemActivityInfo> ActivityInfoList { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        //public long MallID { get; set; }

        /// <summary>
        ///商场名字
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 模板跳转链接（用于存放后台配置“链接”类型时手动输入的地址）
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户名字
        /// </summary>
        public string ShopName { get; set; }

        /// <summary>
        /// 是否万象城回迁数据
        /// </summary>
        public bool IsWxcImport { get; set; }


        /// <summary>
        /// 默认构造
        /// </summary>
        public TempleteActivity()
        {
            CategoryID = 0;
            CategoryName = string.Empty;
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ActivityInfoList = new List<ItemActivityInfo>();
            TargetPageType = TargetPageType.List;
            Type = ActivityType.Activity;
            IsWxcImport = false;
        }
    }

    /// <summary>
    /// 图片信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ItemActivityInfo
    {
        /// <summary>
        /// 目标也类型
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
        /// 是否显示标题（活动名称）
        /// </summary>
        public bool IsDisplayName { get; set; }

        /// <summary>
        /// 是否显示正文
        /// </summary>
        public bool IsDisplayContent { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 图标（宽）
        /// </summary>
        public int? Width { get; set; }

        /// <summary>
        /// 图标（长）
        /// </summary>
        public int? Height { get; set; }

        /// <summary>
        /// 链接地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? EndTime { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public ItemActivityInfo()
        {
            TargetPageType = TargetPageType.List;
            Type = ActivityType.Activity;
            CategoryID = 0;
            CategoryName = string.Empty;
            ActivityID = 0;
            ActivityName = string.Empty;
            Photo = string.Empty;
            Url = string.Empty;
            StartTime = null;
            EndTime = null;
            Content = string.Empty;
        }

    }
}
