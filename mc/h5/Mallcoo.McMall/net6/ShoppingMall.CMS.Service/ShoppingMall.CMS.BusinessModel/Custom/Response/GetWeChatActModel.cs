using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 获取加企微参与用户列表
    /// </summary>
    public class GetWeChatActModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public string ID { get; set; }
        /// <summary>
        /// 活动规则参与人ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 活动规则参与人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 活动规则参与人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }


        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
    }
}
