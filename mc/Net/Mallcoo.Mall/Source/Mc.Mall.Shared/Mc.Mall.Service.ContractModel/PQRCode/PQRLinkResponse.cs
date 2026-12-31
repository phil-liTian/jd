using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Service.ContractModel.PQRCode
{
    public class PQRLinkResponse : ResponseModel<PQRLinkModel>
    {
    }

    public class PQRLinkModel {
        /// <summary>
        ///链接地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        ///1图文消息 2小程序
        /// </summary>
        public int Type { get; set; }
    }

    public class PQRLinkRequest : RequestModel
    {
        //
        // 摘要:
        //    投放点ID
        public string LocationID { get; set; }

        //
        // 摘要:
        //    小程序OpenID
        public string MiniProgramOpenID { get; set; }
        //
        // 摘要:
        //    微信OpenID
        public string OpenID { get; set; }

        //
        // 摘要:
        //   是否需要统计
        public bool NeedStatistic { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }


    }
}
