using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [修改权限分类接口]参数
    /// </summary>
    public class UpdateAuthorityClassifyParam : BaseParam
    {
        /// <summary>
        /// 权限分类ID
        /// </summary>
        public long ACID { get; set; }

        /// <summary>
        /// 权限分类名称
        /// </summary>
        public string ACName { get; set; }
    }
}
