using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    /// <summary>
    /// 2：表示是为api添加商品，否则不是api添加商品
    /// </summary>
    public enum LiveGoodsThirdPartyTag
    {
        [Description("非api添加商品")]
        NotApiAdd = 0,
        [Description("api添加商品")]
        ApiAdd = 2,
    
    }
}
