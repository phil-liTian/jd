using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Util.Net
{
    /// <summary>
    /// 这边配置参数的长度
    /// 这边注意，长度会在序列化等地方被自动过滤掉长度，截取规则从后往前截取，使用中请注意问题
    /// </summary>
    [AttributeUsage(AttributeTargets.Property)]
    public class HttpParamLengthAttribute : Attribute
    {
        public int MaxLength { get; set; }
        public int MinLength { get; set; }

        public HttpParamLengthAttribute(int maxLength)
        {
            this.MaxLength = maxLength;
            this.MinLength = 0;
        }
    }
}
