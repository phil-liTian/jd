using System;

namespace Mc.PayCenter.SDK
{
    /// <summary>
    /// 网络请求中，给属性增加特性，使用在参数序列化和相关传输的格式
    /// </summary>
    public class HttpParamAttribute : Attribute
    {
        /// <summary>
        /// 传输中真正的名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 是否参与签名
        /// </summary>
        public bool NeedSign { get; set; }

        /// <summary>
        /// 表明这条数据是否是在header中使用
        /// </summary>
        public bool IsHeader { get; set; }

        /// <summary>
        /// 最大长度
        /// </summary>
        public int MaxLength { get; set; }


        public HttpParamAttribute(string name, bool needSign = true, bool isHeader = false, int maxLength = Int32.MaxValue)
        {
            Name = name;
            NeedSign = needSign;
            IsHeader = isHeader;
            MaxLength = maxLength;
        }
    }
}