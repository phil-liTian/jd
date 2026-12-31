using Mc.ClientUser.Enum;
using Mc.ClientUser.Service.ContractModel;
using System.Collections.Generic;

namespace Mc.ClientUser.API.HostCore.Models.Alipay
{
    public sealed class WxMemberLoginData
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 登陆Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 是否是会员
        /// </summary>
        public bool IsMember { get; set; }

        /// <summary>
        /// 微信会员平台开卡字段集合
        /// </summary>
        public List<WxMemberOpenCardFieldModel> OpenCardFieldList { get; set; }

        public string OpenCardFieldListStr { get; set; }
    }

    /// <summary>
    /// 微信会员平台开卡字段
    /// </summary>
    public class WxMemberOpenCardFieldModel
    {
        /// <summary>
        /// 字段名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 字段值
        /// </summary>
        public string Value { get; set; }
    }
}