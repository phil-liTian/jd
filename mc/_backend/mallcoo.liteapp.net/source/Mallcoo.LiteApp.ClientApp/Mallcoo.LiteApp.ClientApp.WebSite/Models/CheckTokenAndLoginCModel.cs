using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.ClientApp.WebSite.Models
{
    public class CheckTokenAndLoginCModel
    {
    }

    public class CheckTokenAndLoginRequest: RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 小程序openid
        /// </summary>
        public string MNPopenid { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mnpopenid:{1}", MallID.ToString(), MNPopenid);
        }
    }
}