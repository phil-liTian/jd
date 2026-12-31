using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel.Base
{
    /// <summary>
    /// excel 列注解 按照 字段得顺序
    /// </summary>

    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class ExcelColAttribute : Attribute
    {
        /// <summary>
        /// 列名称
        /// </summary>
        public string CellName { get; set; }


        public ExcelColAttribute(string name)
        {
            this.CellName = name;
        }
    }
}
