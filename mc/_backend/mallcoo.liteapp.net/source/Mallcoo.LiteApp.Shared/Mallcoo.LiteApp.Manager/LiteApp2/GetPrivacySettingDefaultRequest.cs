using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Manager.LiteApp2
{
    /// <summary>
    /// 查询隐私配置
    /// </summary>
    public class GetPrivacySettingDefaultRequest : RequestModel
    {
        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 平台应用Id
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 平台类型，1：微信小程序,2:支付宝小程序，3：云闪付小程序
        /// </summary>
        public long MiniAppType { get; set; }
    }
}
