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
    public class MiniQrcodeBindResponse : BaseAlipayMiniResponse
    {
        public string route_group { get; set; }
    }
}
