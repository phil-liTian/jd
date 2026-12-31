using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Request
{
    /// <summary>
    /// 获取主题下酒标/徽标接口入参
    /// </summary>
    public class GetTitleLabelListRequest : RequestModel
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
        /// 模板ID
        /// </summary>
        public long TemplateID { get; set; }

        /// <summary>
        /// 选择酒标ID
        /// </summary>
        public long LabelID { get; set; }

        /// <summary>
        /// 选择酒标背景ID
        /// </summary>
        public long LabelBackID { get; set; }


        public GetTitleLabelListRequest() {
        }
    }
}
