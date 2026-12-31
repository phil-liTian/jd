using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.MPAPI.ContractModel.Response_Model.Model
{
    /// <summary>
    /// 查询分类返回
    /// </summary>
    public class GetCategoryListModel
    {
        /// <summary>
        /// 分类ID
        /// </summary>
        public long CateID { get; set; }
        /// <summary>
        /// 父类ID
        /// </summary>
        public long ParentID { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 层级
        /// </summary>
        public int Level { get; set; }
    }
}
