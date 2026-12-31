using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.BaseInfo.Response
{
    /// <summary>
    /// 查询小程序用户隐私保护指引
    /// </summary>
    public class GetPrivacySettingResponse : BaseResponse
    {
        /// <summary>
        /// 代码是否存在， 0 不存在， 1 存在
        /// </summary>
        public int code_exist { get; set; }
        /// <summary>
        /// 代码检测出来的用户信息类型（privacy_key）
        /// </summary>
        public string[] privacy_list { get; set; }
        /// <summary>
        /// 要收集的用户信息配置
        /// </summary>
        public List<GetPrivacySettingEntity> setting_list { get; set; }
        /// <summary>
        /// 更新时间
        /// </summary>
        public long update_time { get; set; }
        /// <summary>
        /// 收集方（开发者）信息配置
        /// </summary>
        public OwnerSetting owner_setting { get; set; }
        /// <summary>
        /// 用户信息类型对应的中英文描述
        /// </summary>
        public PrivacyDesc privacy_desc { get; set; }
        /// <summary>
        /// 审核状态，0 审核通过， 1 审核中， 2 审核失败
        /// </summary>
        public int audit_status { get; set; }
    }

    /// <summary>
    /// 审核状态
    /// </summary>
    public enum PrivacyAuditStatus
    {
        [Description("审核通过")]
        AuditSuccess = 0,
        [Description("审核中")]
        Auditing = 1,
        [Description("审核失败")]
        AuditFail
    }

    /// <summary>
    /// 要收集的用户信息配置
    /// </summary>
    public class GetPrivacySettingEntity
    {
        public string privacy_key { get; set; }
        public string privacy_text { get; set; }
        public string privacy_label { get; set; }
    }

    public class OwnerSetting
    {
        public string contact_email { get; set; }
        public string contact_phone { get; set; }
        public string contact_qq { get; set; }
        public string contact_weixin { get; set; }
        public string notice_method { get; set; }
        public string store_expire_timestamp { get; set; }
        public string ext_file_media_id { get; set; }
    }

    /// <summary>
    /// privacy_desc_list
    /// </summary>
    public class PrivacyDesc
    {
        public List<PrivacyDescEntity> privacy_desc_list { get; set; }
    }

    public class PrivacyDescEntity
    {
        public string privacy_desc { get; set; }
        public string privacy_key { get; set; }
    }
}
