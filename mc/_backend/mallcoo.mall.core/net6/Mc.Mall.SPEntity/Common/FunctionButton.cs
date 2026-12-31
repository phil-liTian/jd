using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 系统功能按钮（共用）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FunctionButton : ISysfunctionRes
    {
        /// <summary>
        /// 列表中的序号，从1开始递增
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图片URL
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 图片完整URL(主要用于C端数据)
        /// </summary>
        public string PhotoFullSrc { get; set; }
        /// <summary>
        /// 图片宽度
        /// </summary>
        public double PhotoWidth { get; set; }
        /// <summary>
        /// 图片高度
        /// </summary>
        public double PhotoHeight { get; set; }

        /// <summary>
        /// 图片标题（首页侧边栏有图片标题的应用）
        /// </summary>
        public string PhotoForName { get; set; }
        /// <summary>
        /// 图片标题的图片宽度
        /// </summary>
        public double PhotoForNameWidth { get; set; }
        /// <summary>
        /// 图片标题的图片宽度
        /// </summary>
        public double PhotoForNameHeight { get; set; }

        /// <summary>
        ///排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 系统功能结果描述，如优惠>优惠分类>餐饮优惠，或自定义链接URL（页面上也叫打开内容）
        /// </summary>
        public string ResDesc { get; set; }
        public string Url { get; set; }
        public MSysfunctionList? TarOption { get; set; }
    }
}
