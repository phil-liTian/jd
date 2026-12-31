using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.WeiXin
{
    public class WeiXinMemberCardActivateUrlRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public string card_id { get; set; }
    }
}
