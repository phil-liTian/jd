using Senparc.CO2NET.Helpers.Serializers;
using Senparc.Weixin.Helpers;
using Senparc.Weixin.MP.AdvancedAPIs.Card;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class BaseCardUpdateInfo_My
    {
        /// <summary>
        /// 卡券信息部分
        /// </summary>
        public string card_id { get; set; }
    }
    /// <summary>
    /// 会员卡
    /// </summary>
    public class Card_MemberCardUpdate_My : BaseCardUpdateInfo_My
    {
        public Card_MemberCardUpdateData_My member_card { get; set; }
    }
    /// <summary>
    /// 会员卡数据
    /// </summary>
    public class Card_MemberCardUpdateData_My
    {
        public string background_pic_url { get; set; }
        public string balance_url { get; set; }
        public string bonus_url { get; set; }
        public string activate_url { get; set; }
        [JsonSetting.IgnoreValue(false)]
        public bool wx_activate { get; set; }
        [JsonSetting.IgnoreValue(false)]
        public bool auto_activate { get; set; }
        public string prerogative { get; set; }
        public string balance_rules { get; set; }
        public string bonus_rules { get; set; }
        public string bonus_cleared { get; set; }
        public bool supply_bonus { get; set; }
        public BonusRule bonus_rule { get; set; }
        [JsonSetting.IgnoreValue(0)]
        public int discount { get; set; }
        public Card_MemberCard_Cell_My custom_cell1 { get; set; }
        public bool wx_activate_after_submit { get; set; }
        public string wx_activate_after_submit_url { get; set; }
        public CustomField_My custom_field1 { get; set; }
        public CustomField_My custom_field2 { get; set; }
        public CustomField_My custom_field3 { get; set; }
        public Update_Card_BaseInfoBase_My base_info { get; set; }
        #region 支持小程序跳转相关参数
        public string bonus_app_brand_user_name { get; set; }
        public string bonus_app_brand_pass { get; set; }
        #endregion
    }
    public class Update_Card_BaseInfoBase_My : Senparc.Weixin.MP.AdvancedAPIs.Card.Update_BaseCardInfo
    {
        public string title { get; set; }
        /// <summary>
        /// 中部按钮标题
        /// </summary>
        public string center_title { get; set; }
        public string center_sub_title { get; set; }
        public string center_url { get; set; }
        public Senparc.Weixin.MP.Card_CodeType code_type { get; set; }
        public bool use_all_locations { get; set; }
        public Pay_Info pay_info { get; set; }

        #region 支持小程序跳转相关参数
        public string center_app_brand_user_name { get; set; }
        public string center_app_brand_pass { get; set; }
        public string custom_app_brand_user_name { get; set; }
        public string custom_app_brand_pass { get; set; }
        public string promotion_app_brand_user_name { get; set; }
        public string promotion_app_brand_pass { get; set; }
        #endregion
    }
}
