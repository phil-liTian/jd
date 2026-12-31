using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class WxMinUserInfoRequest : RequestModel
    {
        /// <summary>
        /// 商场的mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 小程序的appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// wx.login获取到的code，用来取sessionkey
        /// </summary>
        public string Code { get; set; }

        /// <summary>
        /// 包括敏感数据在内的完整用户信息的加密数据
        /// </summary>
        public string EncryptedData { get; set; }

        /// <summary>
        /// 加密算法的初始向量
        /// </summary>
        public string Iv { get; set; }

    }
}
