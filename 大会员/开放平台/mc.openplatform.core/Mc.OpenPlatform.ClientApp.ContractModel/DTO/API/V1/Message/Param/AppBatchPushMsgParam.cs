using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Message
{
    /// <summary>
    /// app批量推送消息
    /// </summary>
    public class AppBatchPushMsgParam : BaseParam
    {
        /// <summary>
        /// 手机号列表
        /// </summary>
        public List<string> MobileList { get; set; }

        /// <summary>
        /// 消息标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 消息内容
        /// </summary>
        public string Content { get; set; }
        /// <summary>
        /// 跳转url
        /// </summary>
        public string Url { get; set; }
    }
}
