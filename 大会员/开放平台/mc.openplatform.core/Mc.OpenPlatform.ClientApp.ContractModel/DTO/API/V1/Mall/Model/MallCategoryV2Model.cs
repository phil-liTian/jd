using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Mall.Model
{
    public class MallCategoryV2Model
    {
        /// <summary>
        /// 父级业态ID(code)
        /// </summary>
        public int ParentID { get; set; }

        /// <summary>
        /// 父级业态名称
        /// </summary>
        public string ParentName { get; set; }

        /// <summary>
        /// 业态ID(code)
        /// </summary>
        public int ID { get; set; }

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
        public int Order { get; set; }

        /// <summary>
        /// 业态类型，默认:0或者null，餐饮:1
        /// </summary>
        public int? CategoryType { get; set; }

    }
}
