using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.BaseInfo.Request
{
    /// <summary>
    /// 配置小程序用户隐私保护指引
    /// </summary>
    public class SetPrivacySettingRequest : BaseRequest
    {
        public SetPrivacySettingOwnerSetting owner_setting { get; set; }
        public List<SetPrivacySettingSettingList> setting_list { get; set; }
        /// <summary>
        /// 用户隐私保护指引的版本，1表示现网版本；2表示开发版。默认是2开发版
        /// </summary>
        public int privacy_ver { get; set; }

        public SetPrivacySettingRequest() { }

        public SetPrivacySettingRequest(string miniToken)
        {
            access_token = miniToken;
            owner_setting = new WechatEnity.BaseInfo.Request.SetPrivacySettingOwnerSetting()
            {
                contact_email = "mallcoo.ope@jd.com",
                notice_method = "小程序弹窗",

            };
            setting_list = new List<WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList>()
                    {
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "UserInfo",
                            privacy_text="让您能便捷完善注册账号的头像与昵称"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "Location",
                            privacy_text="提供场内地图、提示、建议、信息收集或是判断券等业务的使用条件"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "Address",
                            privacy_text="线上电商等业务收货填写收货地址"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "Album",
                            privacy_text="用户评论、意见反馈、报名等场景"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "Camera",
                            privacy_text="用户评论、意见反馈、报名等场景"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "PhoneNumber",
                            privacy_text="注册账号、会员开卡必须登记手机号"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "EXIDNumber",
                            privacy_text="付费会员、电商等业务需登记身份证号"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "AlbumWriteOnly",
                            privacy_text="用户分享电商、团购等业务的海报"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "LicensePlate",
                            privacy_text="用户可线上缴纳停车费或绑定车辆信息"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "Invoice",
                            privacy_text="停车缴费等业务便于用户申请开票"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "EXOrderInfo",
                            privacy_text="便于用户自动积分、参与活动获取权益"
                        },
                        new WechatEnity.BaseInfo.Request.SetPrivacySettingSettingList()
                        {
                            privacy_key = "BlueTooth",
                            privacy_text="提供场内地图定位导航服务"
                        },
                    };
        }
    }

    public class SetPrivacySettingOwnerSetting
    {
        public string contact_email { get; set; }
        public string contact_phone { get; set; }
        public string contact_qq { get; set; }
        public string contact_weixin { get; set; }
        public string ext_file_media_id { get; set; }
        public string notice_method { get; set; }
        public string store_expire_timestamp { get; set; }
    }

    public class SetPrivacySettingSettingList
    {
        public string privacy_key { get; set; }
        public string privacy_text { get; set; }
    }
}
