using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 聚合分类接口 dto
    /// </summary>
    public class ProductChosenModel
    {
        /// <summary>
        /// id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 聚合分类名称
        /// </summary>
        public string Name { get; set; }
    }
}
