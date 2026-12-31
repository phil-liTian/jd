using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Enum
{
    public enum WxErrorCode
    {
        [Description("现网已经在灰度发布，不能进行版本回退")]
        RevertFailedGrayReleased = 87011,

        [Description("可能的原因：1:无上一个线上版用于回退 2:此版本为已回退版本，不能回退 3:此版本为回退功能上线之前的版本，不能回退")]
        RevertFailed = 87012,

        [Description("撤回次数达到上限（每天一次，每个月10次）")]
        UndoAuditTimesLimit = 87013,

        [Description("用户绑定的小程序体验者达到上限，请自助去【公众号安全助手】-【绑定查询】-【微信号绑定账号】自行解绑")]
        BindTesterExceedLimit = 85003,

        [Description("您已经绑定当前小程序的体验者")]
        TesterBinded = 85004,

        [Description("本月加急额度不足，请提升提审质量以获取更多额度")]
        SpeedupAuditQuotaFail = 89405
    }
}
