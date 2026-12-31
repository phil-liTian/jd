using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// PQRTemplateMessage
    /// </summary>
    public class PQRTemplateMessage
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public string TemplateID { get; set; }

        /// <summary>
        /// 模板标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        ///示例
        /// </summary>
        public string Demo { get; set; }

        /// <summary>
        /// 参数列表
        /// </summary>
        public List<PQRTemplateParam> PQRTemplateParamList { get; set; }
    }

    /// <summary>
    /// PQRTemplateParam
    /// </summary>
    public class PQRTemplateParam
    {
        /// <summary>
        /// Key
        /// </summary>
        public string Key { get; set; }

        /// <summary>
        /// Key
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Value
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// Color
        /// </summary>
        public string Color { get; set; }
    }

    /// <summary>
    /// 消息内容【小程序卡片、文本消息内容】
    /// </summary>
    public class PQRMessageContent
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 图片
        /// </summary>
        public string ImgUrl { get; set; }

        /// <summary>
        /// 内容
        /// </summary>
        public string Content { get; set; }

    }

}
