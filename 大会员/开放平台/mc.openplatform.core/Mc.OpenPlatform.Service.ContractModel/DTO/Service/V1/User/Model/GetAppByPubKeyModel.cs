using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.Service.ContractModel.DTO.Service.V1.User
{
    /// <summary>
    /// 根据PublicKey获取APPInfo的 出参
    /// </summary>
    public class GetAppByPubKeyModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 应用ID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 开发者ID
        /// </summary>
        public long DevID { get; set; }

        /// <summary>
        /// 开发者名称
        /// </summary>
        public string DevName { get; set; }

        /// <summary>
        /// 私钥（正在使用的）
        /// </summary>
        public string PrivateKey { get; set; }

        /// <summary>
        /// 公钥（正在使用的）
        /// </summary>
        public string PublicKey { get; set; }

        /// <summary>
        /// 集团ID（项目ID）SP_Mall.ProjectConfig.ID
        /// </summary>
        public long ProjectID { get; set; }
    }

    public class GetAppByPubKeyResponse : ResponseModel<GetAppByPubKeyModel> { }
}
