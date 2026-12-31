using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    /// <summary>
    /// 优惠活动展示类型
    /// </summary>
    public enum PromotionDisplayStyle
    {
        /// <summary>
        /// 模式1：原来的图文模式，不变 | 1
        /// </summary>
        SmallGraphic = 1,
        /// <summary>
        /// 模式2：原来的大图模式 | 2
        /// </summary>
        BigGraphicVerlay = 2,
        /// <summary>
        /// 模式3：模式2去掉加上去的底部文字遮罩。即只展示上传的大图 | 3
        /// </summary>
        BigImage = 3,
        /// <summary>
        /// 模式4：将原本在模式2中展示的活动名称和活动时间（精确到日）移至图片下方单独区域 | 4
        /// </summary>
        BigGraphicSeparate = 4,
        /// <summary>
        /// 模式5：一行展示两个活动。每个活动上方为图片（中图），下方为活动名称和活动时间（精确到日）。图片可单独上传，若未上传，则从大图中截取370*230（同模式1的处理方式） | 5
        /// </summary>
        TwoGraphic = 5,

        /// <summary>
        /// 模式6：和原来的模式4相似,区别在于:
        /// 1.用副标题替代活动时间/优惠时间。
        /// 2.底部副标题颜色为商场主题色，文字大小为14px。
        /// 3.活动名称/优惠名称、副标题均居中。
        /// </summary>
        BigGraphicSeparateWithCenterTitle = 6,
    }
}
