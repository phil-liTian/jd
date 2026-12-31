using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 应用类型查询Model
    /// </summary>
    public class GetAppTypeList_Param: BasePageListParam
    {
        /// <summary>
        /// 应用类型名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DeveloperInfoID { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int? Status { get; set; }

        /// <summary>
        /// js
        /// </summary>
        public string JsFunc { get; set; }
    }
}
