using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Business.UserRiskControlClient.Request
{
    public  class InterceptRequest
    {
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string cardNo { get; set; }
        /// <summary>
        /// 拦截点 1 注册  2 登录
        /// </summary>
        public int interceptPoint { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long mallId { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>

        public  string mobile { get; set; }
        /// <summary>
        /// 发生环境 对应SNSType枚举
        /// </summary>
        public int snsType { get; set; }
        /// <summary>
        /// 是否使用组件
        /// </summary>
        public bool useComponent { get; set; }
    }
}
