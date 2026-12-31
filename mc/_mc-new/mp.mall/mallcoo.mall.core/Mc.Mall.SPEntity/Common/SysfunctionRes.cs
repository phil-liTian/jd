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
    /// 系统功能组件共用实体，使用系统功能组件的功能仅记录Sysfunction的ID即可。
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SysfunctionRes : BaseCommonEntity
    {
        /// <summary>
        /// 系统功能的内容类型：自定义链接或系统功能sysfunc
        /// </summary>
        public CmsType CmsType { get; set; }
        /// <summary>
        /// 自定义链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 最终所选的系统功能类型
        /// </summary>
        public SysfuncOptionType OptionType { get; set; }
        /// <summary>
        /// 一级选项
        /// </summary>
        public MSysfunctionList? OptionLevel1 { get; set; }
        /// <summary>
        /// 二级选项
        /// </summary>
        public MSysfunctionList? OptionLevel2 { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }
        /// <summary>
        /// 自定义分类(一级)名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }
        /// <summary>
        /// 自定义分类(二级)名称
        /// </summary>
        public string SubCategoryName { get; set; }
        /// <summary>
        /// 详情ID
        /// </summary>
        public long? RefID { get; set; }
        /// <summary>
        /// 详情名称
        /// </summary>
        public string RefName { get; set; }

        /// <summary>
        /// 系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
        /// </summary>
        public MJsEvent? JsEvent { get; set; }

        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL
        /// </summary>
        public string ResDesc { get; set; }

        public SysfuncUsage Usage { get; set; }

        /// <summary>
        /// 小程序，仅当CmsType==Miniprogram时有效
        /// </summary>
        public SysfunctionResMiniprogram Miniprogram { get; set; }

        /// <summary>
        /// 自定义链接
        /// </summary>
        public List<CustomizeUrl> CustomizeUrls { get; set; }

        /// <summary>
        /// 发布状态：0未发布，1已发布
        /// </summary>
        public int PublishState { get; set; }
        /// <summary>
        /// 描述信息
        /// </summary>
        public string Remarks { get; set; } = "";
    }

    /// <summary>
    /// 系统功能中的小程序类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SysfunctionResMiniprogram
    {
        public string AppID { get; set; }
        public string Path { get; set; }
        public string ExtraData { get; set; }
    }

    /// <summary>
    /// 系统功能中的自定义链接类
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomizeUrl
    {
        public CustomUrlType CustomUrlType { get; set; }
        public string AppID { get; set; }
        public string Path { get; set; }
        public string ExtraData { get; set; }
    }

}
