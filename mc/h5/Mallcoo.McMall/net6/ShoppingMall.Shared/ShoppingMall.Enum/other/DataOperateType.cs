using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 记录操作类型
    /// </summary>
    public enum DataOperateType
    {
        /// <summary>
        /// 上架
        /// </summary>
        [Description("上架")]
        Online=10,

        /// <summary>
        /// 下架（删除算下架）
        /// </summary>
        [Description("下架")]
        Offline =20,
    }
}
