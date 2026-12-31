using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ContractModel
{
    /// <summary>
    /// 精选分类 接口 dto
    /// </summary>
    public class CategoryCustomerModel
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
