using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Enum
{
    /// <summary>
    /// 内容展示方式
    /// </summary>
    public enum ContentModelType
    {
        /// <summary>
        /// 模式1 大图+标题写在图片中
        /// </summary>
        BigPhotoTitleOn = 0,
        /// <summary>
        /// 模式2 大图+标题在图片下方
        /// </summary>
        BigPhotoTitleDown = 1,
        /// <summary>
        /// 模式3 小图+标题在图片左边
        /// </summary>
        SmallPhotoTitleLeft = 2,
        /// <summary>
        /// 模式4 小图+标题在图片下方
        /// </summary>
        SmallPhotoTitleDown = 3,
    }
}
