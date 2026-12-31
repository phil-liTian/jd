using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.AlipayEntity.SourceCode
{
    /// <summary>
    /// 小程序撤销审核
    /// </summary>
    public class MiniVersionAuditCancelEntity : BaseAlipayMiniRequest
    {
        //没有参数，默认撤销当前正在审核的版本
    }
}
