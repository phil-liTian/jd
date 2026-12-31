using Mc.Tuan.API.ContractModel.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Category
{
    /// <summary>
    /// 分类列表查询
    /// </summary>
    public class CategoryListResponse
    {
        /// <summary>
        /// 分类列表
        /// </summary>
        public List<CategoryDto> List { get; set; }
    }

    public class CategoryItemListResponse : ResponseModel<CategoryItemListModel>
    {
    }

    public class CategoryItemListModel
    {
        /// <summary>
        /// 分类列表
        /// </summary>
        public List<CategoryDto> Categories { get; set; }
    }

}
