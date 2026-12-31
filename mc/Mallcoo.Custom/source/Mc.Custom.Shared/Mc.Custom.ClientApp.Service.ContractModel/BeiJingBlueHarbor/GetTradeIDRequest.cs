using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.BeiJingBlueHarbor
{
    public class GetTradeIDRequest : BaseRequest, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string QrCodeUrl { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string GetSearchKey()
        {
            return "MallID:" + MallID;
        }
    }
}
