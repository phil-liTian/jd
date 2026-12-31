using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 物流计价方式
    /// </summary>
    public enum DeliverTemplateType
    {
        /// <summary>
        /// 按件
        /// </summary>
        Piece = 0,
        /// <summary>
        /// 按重量（公斤）
        /// </summary>
        Weight = 1,
    }
}
