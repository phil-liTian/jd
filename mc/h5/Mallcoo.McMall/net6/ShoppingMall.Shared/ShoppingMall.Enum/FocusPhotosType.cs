using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 滚动屏类型
    /// </summary>
    public enum FocusPhotosType
    {
        [Description("")]
        None = 0,

        [Description("首页滚屏")]
        Index = 1,

        [Description("列表滚屏")]
        List = 2,

        [Description("搜索页")]
        Search = 3
    }
}
