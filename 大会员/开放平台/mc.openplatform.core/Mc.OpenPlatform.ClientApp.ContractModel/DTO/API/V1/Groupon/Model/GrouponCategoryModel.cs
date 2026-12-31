using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


/****************************************************************

*   作者：景江涛
*   创建时间：2018/3/27 15:19:54
*   描述说明：
*
*   修改历史：
*

*****************************************************************/

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Groupon.Model
{
 
    /// <summary>
    /// 团购分类传输对象
    /// </summary>
    public class GrouponCategoryModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long CategoryID { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 排序权重
        /// </summary>
        public int Weight { get; set; }
    }

}
