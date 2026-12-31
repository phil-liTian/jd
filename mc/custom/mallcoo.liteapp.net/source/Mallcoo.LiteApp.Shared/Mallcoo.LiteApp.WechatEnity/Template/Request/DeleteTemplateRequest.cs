using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class DeleteTemplateRequest : BaseRequest
    {
        /// <summary>
        /// 要删除的模版ID
        /// </summary>
        public string template_id { get; set; }
    }
}
