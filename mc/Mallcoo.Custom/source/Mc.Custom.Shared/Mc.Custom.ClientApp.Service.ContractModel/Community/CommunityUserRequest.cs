using Mc.Custom.Enum.Community;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 获取社群人物信息
    /// </summary>
    public  class CommunityUserRequest :BaseMallIdRequest
    {

        /// <summary>
        /// 发布类型
        /// </summary>
        public CommunityContentType Type { get; set; }
        /// <summary>
        /// UID获取ShopID
        /// </summary>
        public long CommunityUserID { get; set; }
    }
}
