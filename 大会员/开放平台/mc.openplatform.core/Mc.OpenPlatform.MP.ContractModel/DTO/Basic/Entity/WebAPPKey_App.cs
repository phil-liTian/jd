using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// 应用密钥实体[应用后台分页查询接口专用]
    /// </summary>
    public class APPKey_App
    {
        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 应用ID集合
        /// </summary>
        public List<string> AppIDList { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 是否为临时有效
        /// </summary>
        public bool IsTemporary { get; set; }

        /// <summary>
        /// 失效时间
        /// </summary>
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 废除人ID
        /// </summary>
        public long AnnulID { get; set; }

        /// <summary>
        /// 废除人
        /// </summary>
        public string AnnulName { get; set; }

        /// <summary>
        /// 废除时间
        /// </summary>
        public DateTime AnnulTime { get; set; }
    }
}
