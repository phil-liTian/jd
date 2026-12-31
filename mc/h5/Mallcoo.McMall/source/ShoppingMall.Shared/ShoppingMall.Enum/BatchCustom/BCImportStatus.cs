using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.BatchCustom
{
    /// <summary>
    /// 导入状态
    /// </summary>
    public enum BCImportStatus
    {
        /// <summary>
        /// 待生成预览图
        /// </summary>
        [Description("待生成预览图")]
        UnPreImg=1,

        /// <summary>
        /// 待生成定制单
        /// </summary>
        [Description("待生成定制单")]
        UnGenerate = 2,

        /// <summary>
        /// 生成定制单中
        /// </summary>
        [Description("生成定制单中")]
        Generating =3,

        /// <summary>
        /// 已生成定制单
        /// </summary>
        [Description("已生成定制单")]
        Generated =4,
    }
}
