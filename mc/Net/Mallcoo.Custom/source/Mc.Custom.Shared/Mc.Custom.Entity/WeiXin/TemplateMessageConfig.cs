using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    /// <summary>
    /// 模板消息配置
    /// </summary>
    public class TemplateMessageConfig : LBaseMPEntity
    {
        /// <summary>
        /// 模块
        /// </summary>
        public string Module { get; set; }
        /// <summary>
        /// 微信模板消息ID
        /// </summary>
        public string TemplateID { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 原始内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 示例内容
        /// </summary>
        public string Example { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 小程序APPID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 小程序路径
        /// </summary>
        public string PagePath { get; set; }

        public List<TemplateMessageContentItemModel> ContentParams { get; set; }

    }

    /// <summary>
    /// 模板参数
    /// </summary>
    public class TemplateMessageContentItemModel
    {
        //public string Title { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string Color { get; set; }
    }
}
