using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.MP.ContractModel.DTO.Basic
{
    /// <summary>
    /// [更新应用密钥接口]参数
    /// </summary>
    public class UpdateAppKeyParam : BaseParam
    {
        /// <summary>
        /// 应用ID
        /// </summary>
        public string APPID { get; set; }

        /// <summary>
        /// 应用密钥重置后过期时间(分钟)
        /// </summary>
        public int ExpireTime { get; set; }

        /// <summary>
        /// appkey ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }

        /// <summary>
        /// 私钥
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 公钥
        /// </summary>
        public string PublicKey { get; set; }

    }
}
