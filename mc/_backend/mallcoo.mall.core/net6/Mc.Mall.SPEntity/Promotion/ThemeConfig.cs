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
    /// 主题色配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThemeConfig : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///所在商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        ///主色
        /// </summary>
        public string Theme { get; set; }
        /// <summary>
        /// 主不透明色
        /// </summary>
        public string ThemeOpacity { get; set; }
        /// <summary>
        ///主渐变色
        /// </summary>
        public string ThemeGradient { get; set; }
        /// <summary>
        ///主要文字
        /// </summary>
        public string MainFont { get; set; }
        /// <summary>
        ///次要文字
        /// </summary>
        public string LessFont { get; set; }
        /// <summary>
        ///辅助文字
        /// </summary>
        public string SubFont { get; set; }
        /// <summary>
        ///反白文字
        /// </summary>
        public string SideFont { get; set; }
        /// <summary>
        ///等待提示色
        /// </summary>
        public string WaitStatus { get; set; }
        /// <summary>
        ///正确提示色
        /// </summary>
        public string SuccessStatus { get; set; }
        /// <summary>
        /// 错误提示色
        /// </summary>
        public string DangerStatus { get; set; }
        /// <summary>
        ///警告提示色
        /// </summary>
        public string WarningStatus { get; set; }
        /// <summary>
        ///卡片背景
        /// </summary>
        public string FrontBackground { get; set; }
        /// <summary>
        ///卡片背景 - 背景图地址
        /// </summary>
        public string FrontBackgroundImage { get; set; }
        /// <summary>
        ///卡片背景 - 背景图重复方式
        /// </summary>
        public string FrontBackgroundRepeat { get; set; }
        /// <summary>
        ///卡片背景 - 背景图定位方式
        /// </summary>
        public string FrontBackgroundPosition { get; set; }
        /// <summary>
        ///分割线
        /// </summary>
        public string SplitLine { get; set; }
        /// <summary>
        /// 页面背景
        /// </summary>
        public string FloorBackground { get; set; }
        /// <summary>
        ///页面背景 - 背景图地址
        /// </summary>
        public string FloorBackgroundImage { get; set; }
        /// <summary>
        ///页面背景 - 背景图重复方式
        /// </summary>
        public string FloorBackgroundRepeat { get; set; }
        /// <summary>
        ///页面背景 - 背景图定位方式
        /// </summary>
        public string FloorBackgroundPosition { get; set; }
        /// <summary>
        ///页面标题背景
        /// </summary>
        public string HeadBackground { get; set; }
        /// <summary>
        ///页面标题背景 - 背景图地址
        /// </summary>
        public string HeadBackgroundImage { get; set; }
        /// <summary>
        ///页面标题背景 - 背景图重复方式
        /// </summary>
        public string HeadBackgroundRepeat { get; set; }
        /// <summary>
        ///页面标题背景 - 背景图定位方式
        /// </summary>
        public string HeadBackgroundPosition { get; set; }

    }
}
