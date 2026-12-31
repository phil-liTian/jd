using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Business
{
    /// <summary>
    /// 券工具类
    /// </summary>
    public class CouponTools
    {
        #region 卡券系统客户端代码转换

        /// <summary>
        /// 卡券系统客户端代码转换
        /// </summary>
        /// <param name="code">卡券系统客户端代码</param>
        /// <returns></returns>
        public static int ConvervCode(int code)
        {
            switch (code)
            {
                case 2:
                    return 0;
                case 3:
                    return 2;
                default:
                    return (int)code;
            }
        }

        #endregion

        #region Code转换

        /// <summary>
        /// 卡券系统客户端代码转换
        /// </summary>
        /// <param name="code">卡券系统客户端代码</param>
        /// <returns></returns>
        public static int ConvervAPICode(int code)
        {
            switch (code)
            {
                case 2:
                    return 0;
                case 3:
                    return 2;
                default:
                    return (int)code;
            }
        }
        #endregion
    }
}
