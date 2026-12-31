using System;

namespace Mc.ClientUser.Service.ContractModel
{
    public class DouyinMemberCardCreateModel
    {
        /// <summary>
        /// 是否新会员
        /// </summary>
        public bool NewMember { get; set; }
        
        /// <summary>
        /// 会员等级
        /// </summary>
        public int UserLevel { get; set; }

        /// <summary>
        /// 积分数(积分数量 * 100)。没有接入积分可以返回0
        /// </summary>
        public int Points { get; set; }
        
    }
}