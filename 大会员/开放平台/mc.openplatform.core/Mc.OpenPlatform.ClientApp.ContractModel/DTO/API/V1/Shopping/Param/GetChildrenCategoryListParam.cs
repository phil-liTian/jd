using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Shopping.Param
{
    /// <summary>
    /// 获取第二级分类接口 入参
    /// </summary>
    public class GetChildrenCategoryListParam: BaseParam
    {

        /// <summary>
        /// 上级分类ID
        /// </summary>
        public long ParentID { get; set; }
    }
}
