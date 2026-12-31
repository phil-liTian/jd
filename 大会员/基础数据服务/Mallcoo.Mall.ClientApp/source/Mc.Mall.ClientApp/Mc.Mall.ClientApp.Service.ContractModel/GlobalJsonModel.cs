using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Service.ContractModel
{
    /// <summary>
    /// GlobalJsonModel
    /// </summary>
    public class GlobalJsonModel
    {
        /// <summary>
        /// 商场是否可使用付费会员应用（true：可使用，false：不能使用）
        /// </summary>
        public bool IsGranted { get; set; }
        /// <summary>
        /// 商场配置的付费会员名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 购买协议显示名称
        /// </summary>
        public string AgreementName { get; set; }
    }

    public class GetGlobalJsonResponse : ResponseModel<string>
    {

    }

    public class GetGlobalJsonRequest : RequestModel
    {
        /// <summary>
        /// 页面ID【可为空】
        /// </summary>
        public long? PageID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 平台，页面用于哪个平台，默认为微信
        /// </summary>
        public Enum.PlatForm Platform { get; set; }
        /// <summary>
        /// 页面类型，首页/个人中心等，默认为首页
        /// </summary>
        public Enum.PageBuild.PageType PageType { get; set; }
        /// <summary>
        /// 可不填 根据appid 查询商场的页面配置
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 是否返回默认数据【电商使用】
        /// </summary>
        public bool IsReturnDefault { get; set; }
    }
}
