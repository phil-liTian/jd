using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取送祝福活动分页列表 接口入参
    /// </summary>
    public class GetWineBlessActListRequest : PageBase
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 发起人昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 发起人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 发起人身份类型 null：全部，1：普通用户，2：分享官
        /// </summary>
        public int? UserType { get; set; }

        /// <summary>
        /// 首次发起时间
        /// </summary>
        public DateTime? FirstTimeStart { get; set; }

        /// <summary>
        /// 首次发起时间
        /// </summary>
        public DateTime? FirstTimeEnd { get; set; }
    }
}
