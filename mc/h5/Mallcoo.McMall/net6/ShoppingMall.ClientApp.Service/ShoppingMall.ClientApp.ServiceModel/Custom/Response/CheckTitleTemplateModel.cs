using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 校验主题是否仅有一个模板
    /// </summary>
    public class CheckTitleTemplateModel
    {
        /// <summary>
        /// 仅一个模板
        /// </summary>
        public bool OnlyOneTemplate { get; set; }

        /// <summary>
        /// 模板ID  OnlyOneTemplate为true时，TemplateID有值
        /// </summary>
        public long TemplateID {get; set;}
    }
}
