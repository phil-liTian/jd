using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Response
{
    /// <summary>
    /// 获取邀请好友分享配置
    /// </summary>
    public class GetShareConfigDto
    {
        /// <summary>
        /// 分享标题设置
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 分享内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 分享图片
        /// </summary>
        public string Photo { get; set; }
    }
}
