using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取寄语配置列表 - 新版，支持公共寄语库
    /// </summary>
   public  class CustomWishConfigNewRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 主题ID
        /// </summary>
        public long TitleID { get; set; }

        /// <summary>
        /// 主题模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 酒标ID
        /// </summary>
        public long LabelBackID { get; set; }

    }
}
