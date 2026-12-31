using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [获取所有权限分类接口]返回结果
    /// </summary>
    public class GetAuthorityClassifyAllModel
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
