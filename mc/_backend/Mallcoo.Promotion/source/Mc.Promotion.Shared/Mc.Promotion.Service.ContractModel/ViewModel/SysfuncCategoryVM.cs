using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.ViewModel
{
    public class SysfuncCategoryVM
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 级别：从1开始
        /// </summary>
        public int Level { get; set; }
        /// <summary>
        /// 父级分类的ID，用于多级分类
        /// </summary>
        public string ParentID { get; set; }

        public SysfuncCategoryVM()
        {
            Level = 1;
        }
    }
}
