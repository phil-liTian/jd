using Senparc.Weixin.MP;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;

namespace Mc.Custom.WeiXin.ContractModels
{
    public class CardCreateInfo_My
    {
        public CardCreateInfo_Card_My card { get; set; }
    }
    public class CardCreateInfo_Card_My
    {
        public string card_type { get; set; }
    }
    /// <summary>
    /// 会员卡
    /// </summary>
    public class Card_MemberCard_My : CardCreateInfo_Card_My
    {
        public Card_MemberCardData_My member_card { get; set; }
        public Card_MemberCard_My()
        {
            card_type = CardType.MEMBER_CARD.ToString();
        }
    }
    public class Card_MemberCardData_My : Senparc.Weixin.MP.AdvancedAPIs.Card.Card_MemberCardData
    {
        public CustomField_My custom_field1 { get; set; }
        public string activate_app_brand_user_name { get; set; }
        public string activate_app_brand_pass { get; set; }
        public Card_BaseInfoBase_My base_info { get; set; }
    }

    public class Card_BaseInfoBase_My : Senparc.Weixin.MP.AdvancedAPIs.Card.Card_BaseInfoBase
    {
        /// <summary>
        /// 中部按钮标题
        /// </summary>
        public string center_title { get; set; }
        public string center_sub_title { get; set; }
        public string center_url { get; set; }
        public Pay_Info pay_info { get; set; }
    }

    public class Pay_Info
    {
        public Card_BaseInfo_Swipe_Card swipe_card { get; set; }
    }

    /// <summary>
    /// 刷卡功能结构体，包含is_swipe_card字段
    /// </summary>
    public class Card_BaseInfo_Swipe_Card
    {
        public bool is_swipe_card { get; set; }
        //public bool is_pay_and_qrcode { get; set; }
    }
}
