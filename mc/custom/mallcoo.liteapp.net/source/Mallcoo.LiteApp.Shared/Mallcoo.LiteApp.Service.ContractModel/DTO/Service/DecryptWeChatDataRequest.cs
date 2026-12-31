using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.Service
{
    /// <summary>
    /// 解密微信加密数据方法
    /// </summary>
    public class DecryptWeChatDataRequest : RequestModel
    {
        /// <summary>
        /// MallId
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// AppId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 包括敏感数据在内的完整用户信息的加密数据
        /// </summary>
        public string EncryptedData { get; set; }

        /// <summary>
        /// 加密算法的初始向量
        /// </summary>
        public string Iv { get; set; }

        /// <summary>
        /// 用户的code
        /// </summary>
        public string Code { get; set; }
    }
}
