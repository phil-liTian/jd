using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.Mall.ViewModel.PQR
{
    public class PQRLinkRequest: RequestModel
    {
        //
        // 摘要:
        //    投放点ID
        public string LocationID { get; set; }

        //
        // 摘要:
        //    小程序OpenID
        public string MiniProgramOpenID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }


    }
}