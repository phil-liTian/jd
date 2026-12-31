using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.Url
{
    /// <summary>
    /// 关联普通二维码
    /// </summary>
    public class MiniQrcodeBindEntity : BaseAlipayMiniRequest
    {
        public string route_url { get; set; }
        public string mode { get; set; }
        public string page_redirection { get; set; }
    }
}
