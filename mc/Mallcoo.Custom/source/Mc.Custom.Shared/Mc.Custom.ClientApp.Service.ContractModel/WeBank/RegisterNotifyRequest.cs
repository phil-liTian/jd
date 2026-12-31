using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeBank
{
    public class RegisterNotifyRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 微众appid
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 通知类型(用户激活3)
        /// </summary>
        public string Type { get; set; } = "3";

        /// <summary>
        /// 用户id
        /// </summary>
        public string UserId { get; set; }

        public string GetSearchKey()
        {
            return $"{UserId}";
        }
    }
}
