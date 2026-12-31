using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Enum.Custom
{
    /// <summary>
    /// 设备接口类型
    /// </summary>
    public enum PrinterTypeEnum
    {

        /// <summary>
        /// 无意义
        /// </summary>
        None=0,

        /// <summary>
        /// 网口
        /// </summary>
        [Description("网口")]
        Ethernet = 1,

        /// <summary>
        /// 串口
        /// </summary>
        [Description("串口")]
        SerialPort =2,

        /// <summary>
        /// 并口
        /// </summary>
        [Description("并口")]
        LPT=3,

        /// <summary>
        /// USB口
        /// </summary>
        [Description("USB口")]
        USB=4,
    }
}
