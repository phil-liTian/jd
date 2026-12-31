using Mc.Promotion.MPAPI.ContractModel.Response_Model.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model
{
    /// <summary>
    /// 获取分类列表
    /// </summary>
    public class GetCategoryListResponse
    { 
        /// <summary>
        /// 查询分类返回
        /// </summary>
       public List<GetCategoryListModel> CategoryListModels { get; set; }
    }
}
