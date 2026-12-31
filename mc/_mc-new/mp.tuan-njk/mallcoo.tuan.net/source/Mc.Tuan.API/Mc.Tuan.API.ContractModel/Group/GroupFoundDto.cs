using Mc.Tuan.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.API.ContractModel.Group
{
    public class GroupFoundDto
    {
        /// <summary>
        ///主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 团长头像
        /// </summary>
        public string LeaderAvatar { get; set; }
        /// <summary>
        /// 团长昵称
        /// </summary>
        public string LeaderNickName { get; set; }

        /// <summary>
        /// 成团人数
        /// </summary>
        public int GroupPeopleNumber { get; set; }
        /// <summary>
        /// 参团人数
        /// </summary>
        public int OfferedNumber { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public long ExpireTime { get; set; }
        /// <summary>
        /// 拼单成功时间
        /// </summary>
        public long FormSuccessTime { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallId { get; set; }

        #region 团购信息
        /// <summary>
        /// 团购Id
        /// </summary>
        public long TuanId { get; set; }

        /// <summary>
        /// 团购名称
        /// </summary>
        public string TuanName { get; set; }
        #endregion

        /// <summary>
        /// 是否已经参与
        /// </summary>
        public bool IsOffered { get; set; }

        /// <summary>
        /// 判断该客户是否拼主
        /// </summary>
        public bool IsMaster { get; set; }

        /// <summary>
        /// 参团订单号
        /// </summary>
        public string OfferedOrderID { get; set; }

        /// <summary>
        /// 拼团状态
        /// </summary>
        public GroupStatus GroupStatus { get; set; }


        public List<GroupMemberInfo> GroupMemberInfos { get; set; }
    }

    public class GroupMemberInfo
    {
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 用户Id
        /// </summary>
        public long UserId { get; set; }
    }
}
