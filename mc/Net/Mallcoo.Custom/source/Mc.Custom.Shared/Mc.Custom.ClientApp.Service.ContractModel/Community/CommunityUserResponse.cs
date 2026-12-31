using Mc.Custom.Enum.Community;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// 用户信息
    /// </summary>
    public  class CommunityUserResponse:ResponseModel<CommunityUserModel>
    {
    }
    /// <summary>
    /// 用户信息详情
    /// </summary>
    public class CommunityUserModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string UserAvatar { get; set; }

        /// <summary>
        /// 点赞数量
        /// </summary>

        public long LikeCount;
        /// <summary>
        /// 发布类型
        /// 猫管家-PGC发布的时候
        /// uid等于shopid
        /// nickName等于shopName
        /// userAvatar等于shopLogo
        /// </summary>
        public CommunityContentType Type { get; set; } 


    }
}
