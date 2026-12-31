using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.PaymentProvider.BasicProvider
{
    /// <summary>
    /// 基础信息属性
    /// </summary>
    public class MsgAttribute : Attribute
    {
        /// <summary>
        /// 信息类型
        /// </summary>
        public string msgType { get; set; }
    }
}
