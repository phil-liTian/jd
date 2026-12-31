using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    /// <summary>
    /// 员工分享官拉新活动参与记录
    /// </summary>
    public class StaffLaXinActItemModel
    { /// <summary>
      /// 参与用户ID
      /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 参与用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 参与用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 参与时间
        /// </summary>
        public DateTime ParticipationTime { get; set; }
    }
}
