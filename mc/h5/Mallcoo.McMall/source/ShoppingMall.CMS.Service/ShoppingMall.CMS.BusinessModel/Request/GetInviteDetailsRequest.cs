using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Request
{
    /// <summary>
    /// 获取邀请明细接口入参
    /// </summary>
    public class GetInviteDetailsRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 邀请记录ID
        /// </summary>
        public long ID { get; set; }
    }
}
