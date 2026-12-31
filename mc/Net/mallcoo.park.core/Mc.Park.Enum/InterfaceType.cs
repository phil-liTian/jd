using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Park.Enum
{
    /// <summary>
    /// 车场接口类型
    /// </summary>
    public enum InterfaceType
    {
        /// <summary>
        ///  HttpGet|0
        /// </summary>
        HttpGet = 0,

        /// <summary>
        /// HttpPost|1
        /// </summary>
        HttpPost = 1,

        /// <summary>
        /// WebService|2
        /// </summary>
        WebService = 2
    }
}
