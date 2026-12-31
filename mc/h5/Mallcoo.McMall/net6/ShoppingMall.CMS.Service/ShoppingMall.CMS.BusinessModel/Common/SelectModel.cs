using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 下拉选择公共 实体
    /// </summary>
    public class SelectModel
    {
        /// <summary>
        /// 下拉选项 值
        /// </summary>
        public long Value { get; set; }
        /// <summary>
        /// 拉下选项 名称
        /// </summary>
        public string Text { get; set; }
    }
}
