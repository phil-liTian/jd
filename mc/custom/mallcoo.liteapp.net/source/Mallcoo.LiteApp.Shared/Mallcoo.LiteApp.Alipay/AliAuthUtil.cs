using Aop.Api;
using Aop.Api.Request;
using Aop.Api.Response;
using Mallcoo.LiteApp.AlipayEntity.auth;
using Mallcoo.LiteApp.Business;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Alipay
{
    public class AliAuthUtil
    {
        private ILitelog liteLog;
        public AliAuthUtil(ILitelog liteLog)
        {
            this.liteLog = liteLog;
        }
    }
}
