using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [新增权限分类接口]参数
    /// </summary>
    public class AddAuthorityClassifyParam : BaseParam
    {
        /// <summary>
        /// 权限分类名称
        /// </summary>
        public string ACName { get; set; }
    }
}
