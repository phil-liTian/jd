using Mc.ClientUser.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel
{
    public class SecretRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 有赞云分配的应用client_id
        /// </summary>
        public string Client_Id { get; set; }
        /// <summary>
        /// 有赞云分配的应用client_secret
        /// </summary>
        public string Client_Secret { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public string ShopID { get; set; }
    }
}
