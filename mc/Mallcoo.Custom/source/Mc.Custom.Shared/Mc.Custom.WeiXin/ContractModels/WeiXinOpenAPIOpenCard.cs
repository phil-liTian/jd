using Mc.Custom.Entity.MallcooOpenPlatform;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModel
{
    public class WeiXinOpenAPIOpenCardRequest : RequestModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
    }

    public class WeiXinOpenAPIOpenCardResponse : BaseOpenPlatformModel<WeiXinOpenAPIOpenCardModel>
    {

    }

    public class WeiXinOpenAPIOpenCardModel
    {
        /// <summary>
        /// 用户在当前应用下的唯一标识
        /// </summary>
        public string OpenUserID { get; set; }

        /// <summary>
        /// 授权获取用户信息的Ticket
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 回调地址
        /// </summary>
        public string CallbackUrl { get; set; }
    }
}
