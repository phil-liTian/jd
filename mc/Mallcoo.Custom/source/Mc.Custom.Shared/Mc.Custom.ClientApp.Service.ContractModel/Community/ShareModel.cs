using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取分享设置
    /// </summary>
    public class ShareModel
    {
        /// <summary>
        /// 转发图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 转发标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户名称
        /// </summary>
        public string UserName { get; set; }
    }
}
