using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Enum.XTD
{
    /// <summary>
    /// 会员日的模块
    /// </summary>
    public  enum MemberDayModule
    {
        /// <summary>
        ///积分秒杀
        /// </summary>
        [Description("积分秒杀")]
        SeckillGift=1,
        /// <summary>
        ///超级品牌日
        /// </summary>
        [Description("超级品牌日")]
        SuperBrand =2,
        /// <summary>
        ///超值兑换
        /// </summary>
        [Description("超值兑换")]
        ExcellentValue =3,
        /// <summary>
        ///单图文模板
        /// </summary>
        [Description("单图文模板")]
        GraphicTemplate =4,
    }
}
