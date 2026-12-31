using System;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 
    /// </summary>
    public class MeiTuanMemberCardCreateRequest : RequestModel
    {
        /// <summary>
        /// 请求唯一ID
        /// </summary>
        public string UniqueId { get; set; }
        
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        
        /// <summary>
        /// 平台用户ID（混淆）
        /// </summary>
        public string OpUserId { get; set; }
        
        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Phone { get; set; }
        
        /// <summary>
        /// 所属平台，美团-MT，大众点评-DP
        /// </summary>
        public string Source { get; set; }
        
        /// <summary>
        /// 会员姓名
        /// </summary>
        public string Name { get; set; }
        
        /// <summary>
        /// 身份证号
        /// </summary>
        public string IdentityNum { get; set; }
        
        /// <summary>
        /// 性别: 1-女 2-男
        /// </summary>
        public string Gender { get; set; }
        
        /// <summary>
        /// 生日,格式yyyy-MM-dd
        /// </summary>
        public string Birthday { get; set; }
    }

    /// <summary>
    /// 商场会员无感积分授权通知
    /// </summary>
    public class MeiTuanMemberPointAuthRequest : RequestModel
    {
        /// <summary>
        /// 请求唯一ID
        /// </summary>
        public string UniqueId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 混淆后平台用户id
        /// </summary>
        public string OpUserId { get; set; }

        /// <summary>
        /// 三方会员卡号ID
        /// </summary>
        public string MemberCard { get; set; }

        /// <summary>
        /// 所属平台，美团：MT 点评：DP
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 会员卡方案适用美团门店ID(混淆)
        /// </summary>
        public string OpPoiId { get; set; }

        /// <summary>
        /// 会员卡方案适用门店三方编码
        /// </summary>
        public string PlanShopExternalCode { get; set; }
    }

    /// <summary>
    /// 美团点评会员注销解绑通知
    /// </summary>
    public class MeiTuanMemberCardCancelRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 平台用户ID（混淆）
        /// </summary>
        public string OpUserId { get; set; }

        /// <summary>
        /// 所属平台，美团-MT，大众点评-DP
        /// </summary>
        public string Source { get; set; }

        /// <summary>
        /// 三方会员卡号（可选；不一致仍解绑）
        /// </summary>
        public string MemberCard { get; set; }

        /// <summary>
        /// 消息唯一ID（可选，便于日志追踪）
        /// </summary>
        public string UniqueId { get; set; }
    }
}