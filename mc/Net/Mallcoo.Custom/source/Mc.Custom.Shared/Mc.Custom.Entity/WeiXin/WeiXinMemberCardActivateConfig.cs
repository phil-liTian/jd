using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    /// <summary>
    /// 微信会员卡开卡字段配置
    /// https://developers.weixin.qq.com/doc/offiaccount/Cards_and_Offer/Membership_Cards/Create_a_membership_card.html#16
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeiXinMemberCardActivateConfig : LBaseMPEntity
    {
        /// <summary>
        /// 必填
        /// </summary>
        public WeiXinMemberCardActivateConfig_Form required_form { get; set; }
        /// <summary>
        /// 选填
        /// </summary>
        public WeiXinMemberCardActivateConfig_Form optional_form { get; set; }
    }
    /// <summary>
    /// 微信会员卡开卡字段配置 - 字段选项
    /// </summary>
    public class WeiXinMemberCardActivateConfig_Form
    {
        /// <summary>
        /// 是否允许用户修改资料
        /// </summary>
        public bool is_can_modify { get; set; }
        /// <summary>
        /// 微信格式化 - key:微信指定的枚举值,value:猫酷UserInfo字段
        /// </summary>
        public Dictionary<string, string> common_field_dic { get; set; }

        ///// <summary>
        ///// 自定义格式化
        ///// </summary>
        //public List<object> custom_field_list { get; set; }
        ///// <summary>
        ///// 自定义富文本
        ///// </summary>
        //public List<object> rich_field_list { get; set; }
    }
}
