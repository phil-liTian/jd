using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum
{
    /// <summary>
    /// 导入状态
    /// </summary>
    public enum ImportStatusEnum
    {
        /// <summary>
        /// 未导入
        /// </summary>
        [Description("未导入")]
        UnImport=1,
        /// <summary>
        /// 导入中
        /// </summary>
        [Description("导入中")]
        Importing =2,
        /// <summary>
        /// 导入成功
        /// </summary>
        [Description("导入成功")]
        Imported =3,
        /// <summary>
        /// 导入失败
        /// </summary>
        [Description("导入失败")]
        ImportFail =10,
    }
}
