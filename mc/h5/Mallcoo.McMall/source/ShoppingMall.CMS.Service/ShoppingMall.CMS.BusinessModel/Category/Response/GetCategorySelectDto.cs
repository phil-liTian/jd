using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Category.Response
{
    /// <summary>
    /// 获取分类下拉数据
    /// </summary>
    public class GetCategorySelectDto
    {

        /// <summary>
        /// 分类Id
        /// </summary>
        public long Id { get; set; }

        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }
    }
}
