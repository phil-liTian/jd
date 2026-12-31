using Mall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    /// <summary>
    /// 返回
    /// </summary>
    public class MallcooBrandDomain
    {
        /// <summary>
        /// 品牌数据
        /// </summary>
        public List<Brand> Brands { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public MallcooBrandDomain()
        {
            this.Brands = new List<Brand>();
        }
    }
}
