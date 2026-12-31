using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.Url
{
    public class MiniQrcodeUnbindRequest : BaseAlipayMiniRequest
    {
        public string route_group { get; set; }
    }
}
