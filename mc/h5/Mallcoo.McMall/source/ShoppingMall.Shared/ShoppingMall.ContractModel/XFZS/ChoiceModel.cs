using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel.XFZS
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

        /// <summary>
        /// 命中的Function
        /// </summary>
        public FunctionCall FunctionCall { get; set; }
    }

    /// <summary>
    /// 命中的Function
    /// </summary>
    public class FunctionCall
    {
        /// <summary>
        /// 函数名
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 函数参数
        /// </summary>
        public string Arguments { get; set; }
    }
}
