using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.Aigc.Response
{
    /// <summary>
    /// 回复对象
    /// </summary>
    public class ChoiceModel
    {
        /// <summary>
        /// 回复文本
        /// </summary>
        public string Text { get; set; }

        /// <summary>
        /// 回答索引
        /// </summary>
        public int Index { get; set; }

        /// <summary>
        /// 结束标识
        /// </summary>
        public string FinishReason { get; set; }
    }
}
