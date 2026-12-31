using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;

namespace WuYue.BI.Enum
{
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
            DescriptionAttribute attribute = fieldInfo.GetCustomAttribute<DescriptionAttribute>(false);
            if (attribute != null)
            {
                description = attribute.Description;
            }
            return description;
        }
        #endregion

        #region 获取枚举EnumValue内容
        /// <summary>
        /// 获取枚举的Description属性
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static string Value(this System.Enum value)
        {
            if (value == null)
            {
                throw new ArgumentNullException("value");
            }

            string res = value.ToString();
            FieldInfo fieldInfo = value.GetType().GetField(res);
            if (fieldInfo == null)
            {
                return "";
            }
            var attribute = fieldInfo.GetCustomAttribute<EnumValueAttribute>(false);
            if (attribute != null)
            {
                res = attribute.Value;
            }
            return res;
        }
        #endregion

    }
}
