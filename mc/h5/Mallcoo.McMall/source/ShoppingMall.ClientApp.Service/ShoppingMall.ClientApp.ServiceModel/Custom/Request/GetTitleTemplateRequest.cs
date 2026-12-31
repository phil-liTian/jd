using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取主题模板信息接口入参
    /// </summary>
    public class GetTitleTemplateRequest : RequestModel
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        public GetTitleTemplateRequest() {
        }
    }
}
