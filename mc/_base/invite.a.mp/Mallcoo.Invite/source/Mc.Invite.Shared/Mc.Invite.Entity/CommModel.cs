using Mc.Invite.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Invite.Entity
{
    public class SubDisplayNameAttribute : DisplayNameAttribute
    {
        public double Order { get; set; }
        public string PropertieName { get; set; }
        /// <summary>
        /// 枚举转换类型
        /// </summary>
        public EnumStringTypeEnum EnumStringType { get; set; }
        /// <summary>
        /// 时间格式化类型
        /// </summary>
        public string DateTimeFormatString { get; set; }
        /// <summary>
        /// Excel导出
        /// </summary>
        /// <param name="displayName">表头</param>
        /// <param name="Order">排序</param>
        /// <param name="enumStringType">枚举值类型 默认读取Description</param>
        /// <param name="DateTimeFormatString">时间格式化类型，默认 yyyy-MM-dd HH:mm:ss</param>
        public SubDisplayNameAttribute(string displayName, double Order = 0, EnumStringTypeEnum enumStringType = EnumStringTypeEnum.Description, string DateTimeFormatString = "yyyy-MM-dd HH:mm:ss") : base(displayName)
        {
            this.Order = Order;
            this.EnumStringType = enumStringType;
            this.DateTimeFormatString = DateTimeFormatString;
        }
    }
}
