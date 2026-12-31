using System;

namespace Mc.ClientUser.Service.ContractModel
{
    public class MeiTuanMemberCardCreateModel
    {
        /// <summary>
        /// 是否新会员
        /// </summary>
        public bool IsNewMember { get; set; }
        
        /// <summary>
        /// 会员卡号 
        /// </summary>
        public string MemberCard { get; set; }
        
        /// <summary>
        /// 会员等级
        /// 互通的会员等级，三方与美团指定合作等级
        /// 传参时传对应等级1、2、3、4、5...
        /// 注意：最低等级是1
        /// </summary>
        public string MemberLevel { get; set; }
        
        /// <summary>
        /// 过期时间
        /// </summary>
        public long ExpireDate { get; set; }
    }

    public class MeiTuanMemberPointAuthModel
    {
        /// <summary>
        /// 会员积分总数 - 美团响应要求的必需字段
        /// </summary>
        public string Points { get; set; }
    }
}