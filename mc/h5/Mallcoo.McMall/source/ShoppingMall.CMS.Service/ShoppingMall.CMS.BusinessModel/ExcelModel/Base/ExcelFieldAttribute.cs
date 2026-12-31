using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// excel 列注解 按照 CellIndex的 位置
    /// </summary>
    [AttributeUsage(AttributeTargets.Property, AllowMultiple = true)]
    public class ExcelFieldAttribute : Attribute
    {
        /// <summary>
        /// 列名称
        /// </summary>
        public string CellName { get; set; }
        /// <summary>
        /// 列序号
        /// </summary>
        public int CellIndex { get; set; }


        public ExcelFieldAttribute(string name, int cellIndex)
        {
            this.CellName = name;
            this.CellIndex = cellIndex;
        }
    }
}
