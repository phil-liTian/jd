using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 分享
    /// </summary>
    public class MPShareCModel
    {
        public long MallID { get; set; }

        public string Title { get; set; }

        public string Content { get; set; }

        public string Image { get; set; }

        public string Url { get; set; }
    }
     
    public class MPShareGetResponse : ResponseModel<MPShareCModel>
    {

    }

    /// <summary>
    /// 微信分享的jssdk参数
    /// </summary>
    public class WxConfigRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; } 

        /// <summary>
        /// 手机号
        /// </summary>
        public string Url { get; set; }
    }
}
