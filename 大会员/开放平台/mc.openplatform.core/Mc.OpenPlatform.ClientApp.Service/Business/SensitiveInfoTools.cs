using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Business
{
    /// <summary>
    /// 敏感字段过滤工具
    /// </summary>
    public class SensitiveInfoTools
    {
        /// <summary>
        /// 过滤数据
        /// </summary>
        /// <param name="IsCheckSensitiveInfo">是否启用敏感信息检查</param>
        /// <param name="DisableOutput">禁止输出</param>
        /// <param name="data">带过滤数据</param>
        /// <returns></returns>
        public static string FilterData(bool IsCheckSensitiveInfo,bool DisableOutput,string data)
        {
            if (IsCheckSensitiveInfo && DisableOutput)
            {
                return null;
            }

            return data;
        }
    }
}
