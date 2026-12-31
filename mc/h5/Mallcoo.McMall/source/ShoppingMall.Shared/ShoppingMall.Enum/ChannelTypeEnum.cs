using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 商品来源渠道
    /// </summary>
    public enum ChannelTypeEnum
    {

        None=0,
        /// <summary>
        /// 卓越导购屏
        /// </summary>
        [Description("导购屏")]
        DGP=1,
        
        /// <summary>
        /// 店员
        /// </summary>
        [Description("店员")]
        ShopAssistant =2,

        /// <summary>
        /// 直播间
        /// </summary>
        [Description("直播间")]
        LiveRoom =3
    }
}
