using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Raven.Rpc.IContractModel;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    /// <summary>
    /// 生成临时票据
    /// </summary>
    public class GetTicketCModel
    {
    }

    public class GetTicketRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// PublicKey
        /// </summary>
        public string PublicKey { get; set; }

        public string GetSearchKey()
        {
            return string.Format("appid:{0},mid:{1}", AppID.ToString(), MallID.ToString());
        }
    }
}