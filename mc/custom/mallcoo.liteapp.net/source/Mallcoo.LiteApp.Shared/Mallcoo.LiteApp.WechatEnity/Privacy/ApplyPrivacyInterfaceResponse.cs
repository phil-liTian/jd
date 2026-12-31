using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.Privacy
{
    /// <summary>
    /// 获取接口列表
    /// </summary>
    public class ApplyPrivacyInterfaceResponse : BaseResponse
    {
        /// <summary>
        /// 审核单id
        /// </summary>
        public string audit_id { get; set; }
    }

}
