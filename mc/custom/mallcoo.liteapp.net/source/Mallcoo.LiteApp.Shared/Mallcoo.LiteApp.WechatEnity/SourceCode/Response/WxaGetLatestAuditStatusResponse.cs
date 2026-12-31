using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaGetLatestAuditStatusResponse : BaseResponse
    {
        /// <summary>
        /// 最新的审核ID
        /// </summary>
        public string auditid { get; set; }

        /// <summary>
        /// 审核状态，其中0为审核成功，1为审核失败，2为审核中
        /// </summary>
        public int status { get; set; }

        /// <summary>
        /// 当status=1，审核被拒绝时，返回的拒绝原因
        /// </summary>
        public string reason { get; set; }
    }
}

/*
返回码       说明
-1          系统繁忙
86000       不是由第三方代小程序进行调用
86001       不存在第三方的已经提交的代码
85012       无效的审核id
 */
