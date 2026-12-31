using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Mc.MPUserIdentity.AuthService.Client.Mvc
{
    /// <summary>
    /// 接入之后，该方法不走商场维保过期验证及商户冻结验证
    /// </summary>
    public class IgnoreCheckMallAttribute : ActionFilterAttribute
    {

    }
}
