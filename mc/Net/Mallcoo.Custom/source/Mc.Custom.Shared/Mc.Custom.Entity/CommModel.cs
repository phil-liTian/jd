using Mc.Custom.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 导出Excel功能支持
    /// </summary>
    public class SubDisplayNameAttribute : DisplayNameAttribute
    {
        /// <summary>
        /// 排序，正序
        /// </summary>
        public double Order { get; set; }
        /// <summary>
        /// 表头字段名
        /// </summary>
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
        /// Excel导出配置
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

    /// <summary>
    /// Excel导出辅助
    /// </summary>
    public class ExcelExportElementAttribute : SubDisplayNameAttribute
    {
        /// <summary>
        /// 合并行（相同字段值）
        /// </summary>
        public bool IsRowSpan { get; set; }
        /// <summary>
        /// 指定字段的值（一致时才合并行）
        /// </summary>
        public string RowSpanTagSameElement { get; set; }
        /// <summary>
        /// 行合并开始索引
        /// </summary>
        public int RowSpanStartIndex { get; set; }
        /// <summary>
        /// 行合并结束索引
        /// </summary>
        public int RowSpanEndIndex { get; set; }
        /// <summary>
        /// 求和字段
        /// </summary>
        public bool IsSumElement { get; set; }
        /// <summary>
        /// 求和数据字段
        /// </summary>
        public string SumSourceElement { get; set; }
        /// <summary>
        /// Excel导出配置 - 还未实现求和功能！
        /// </summary>
        /// <param name="displayName">表头</param>
        /// <param name="Order">排序</param>
        /// <param name="isRowSpan">是否合并行</param>
        /// <param name="rowSpanTagSameElement">指定字段的值一致时才合并行(需为导出字段)</param>
        /// <param name="isSumElement">是否为求和字段(求和字段无需自身一致，使用rowSpanTagSameElement指示字段，一致时求和)</param>
        /// <param name="sumSourceElement">求和数据字段(为空时代表计算自身)</param>
        /// <param name="enumStringType">枚举值类型 默认读取Description</param>
        /// <param name="DateTimeFormatString">时间格式化类型，默认 yyyy-MM-dd HH:mm:ss</param>
        public ExcelExportElementAttribute(string displayName, double Order, bool isRowSpan = false, string rowSpanTagSameElement = null, bool isSumElement = false,
            string sumSourceElement = null, EnumStringTypeEnum enumStringType = EnumStringTypeEnum.Description, string DateTimeFormatString = "yyyy-MM-dd HH:mm:ss") : base(displayName, Order, enumStringType, DateTimeFormatString)
        {
            IsRowSpan = isRowSpan;
            RowSpanTagSameElement = rowSpanTagSameElement;
            IsSumElement = isSumElement;
            SumSourceElement = sumSourceElement;
        }
    }

    public class ExcelExportBooleanAttribute : ExcelExportElementAttribute
    {
        public string TrueValue { get; set; }
        public string FalseValue { get; set; }
        public string NullValue { get; set; }
        public string GetValue(bool? inbool)
        {
            return inbool.HasValue ? (inbool.Value ? TrueValue : FalseValue) : NullValue;
        }

        public ExcelExportBooleanAttribute(string displayName, double Order = 0, string trueValue = "是", string falseValuse = "否", string nullValue = "") : base(displayName, Order)
        {
            TrueValue = trueValue;
            FalseValue = falseValuse;
            NullValue = nullValue;
        }
    }

    /// <summary>
    /// 商场
    /// </summary>
    public class SimpleMallModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string Name { get; set; }
    }
}
