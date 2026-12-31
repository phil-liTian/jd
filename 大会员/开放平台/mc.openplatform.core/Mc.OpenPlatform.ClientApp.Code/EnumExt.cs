using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.Code
{
    /// <summary>
    /// 枚举扩展
    /// </summary>
    public static class EnumExt
    {
        #region 获取枚举Description内容

        /// <summary>
        /// 获取枚举的Description属性
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Description(this System.Enum value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            string description = value.ToString();
            FieldInfo fieldInfo = value.GetType().GetField(description);
            if (fieldInfo == null)
            {
                return "";
            }
            DescriptionAttribute[] attributes = (DescriptionAttribute[])fieldInfo.GetCustomAttributes(typeof(DescriptionAttribute), false);
            if (attributes != null && attributes.Length > 0)
            {
                description = attributes[0].Description;
            }
            else
            {
                description = value.ToString();//如果没有设置Description返回英文
            }
            return description;
        }

        #endregion
    }
}
