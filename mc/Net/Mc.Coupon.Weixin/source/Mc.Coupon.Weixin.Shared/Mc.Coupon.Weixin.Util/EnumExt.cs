using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;

namespace Mc.Coupon.Weixin.Util
{
    public static class EnumExt
    {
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
        /// <summary>
        /// 枚举字符串格式获取枚举值
        /// </summary>
        /// <param name="str"></param>
        /// <returns></returns>
        public static int ToEnum(this string value,Type enumType)
        {
            return (int)Enum.Parse(enumType, value);
        }
    }
}