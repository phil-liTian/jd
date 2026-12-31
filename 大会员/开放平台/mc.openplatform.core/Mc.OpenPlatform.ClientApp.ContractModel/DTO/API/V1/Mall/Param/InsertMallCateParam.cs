using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Param
{
    /// <summary>
    /// 新增业态入参
    /// </summary>
    public class InsertMallCateParam
    {
        /// <summary>
        /// 父业态ID（如果新增的业态是一级业态则不需要填写）
        /// </summary>
        public int? ParentID { get; set; }

        /// <summary>
        /// 业态名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; } = 0;

        /// <summary>
        /// 业态类型，默认:0或者null，餐饮:1
        /// </summary>
        public int? CategoryType { get; set; }
    }
}
