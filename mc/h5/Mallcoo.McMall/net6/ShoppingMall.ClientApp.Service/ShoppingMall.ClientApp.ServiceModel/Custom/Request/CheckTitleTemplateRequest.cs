using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 校验主题是否仅有一个模板
    /// </summary>
    public class CheckTitleTemplateRequest: RequestModel
    {
        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
}
