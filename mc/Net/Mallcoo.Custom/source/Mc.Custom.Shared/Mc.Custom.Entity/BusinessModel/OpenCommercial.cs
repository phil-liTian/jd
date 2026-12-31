using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BusinessModel
{
    /// <summary>
    /// 开放平台返回业态模型
    /// </summary>
    public class OpenCommercial
    {
        /// <summary>
        /// 父级业态ID
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 父级业态名称
        /// </summary>
        public string ParentName { get; set; }
        /// <summary>
        /// 业态ID
        /// </summary>
        public int ID { get; set; }
        /// <summary>
        /// 是   业态名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 否   图标
        /// </summary>
        public string Icon { get; set; }
        /// <summary>
        /// 否   排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 否   业态类型，默认:0或者null，餐饮:1
        /// </summary>
        public int? CategoryType { get; set; }

    }
}
