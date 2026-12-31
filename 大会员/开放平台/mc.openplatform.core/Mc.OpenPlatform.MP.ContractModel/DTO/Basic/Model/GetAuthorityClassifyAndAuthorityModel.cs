using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [获取所有权限分类与权限接口]返回结果
    /// </summary>
    public class GetAuthorityClassifyAndAuthorityModel
    {
        /// <summary>
        /// 权限分类ID
        /// </summary>
        public long ACID { get; set; }

        /// <summary>
        /// 权限分类名称
        /// </summary>
        public string ACName { get; set; }

        /// <summary>
        /// 权限集合
        /// </summary>
        public List<Authority_GetAuthorityClassifyAndAuthority> AuthorityList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetAuthorityClassifyAndAuthorityModel()
        {
            AuthorityList = new List<Authority_GetAuthorityClassifyAndAuthority>();
        }
    }
}
