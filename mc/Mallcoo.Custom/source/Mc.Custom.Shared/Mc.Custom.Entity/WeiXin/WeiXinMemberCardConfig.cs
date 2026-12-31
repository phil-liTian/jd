using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.WeiXin
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class WeiXinMemberCardConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        public long MallID { get; set; }

        /// <summary>
        /// 微信会员卡ID
        /// </summary>
        public string card_id { get; set; }
        /// <summary>
        /// 微信会员卡ID - 重置前
        /// </summary>
        public List<string> card_id_olds { get; set; }

        /// <summary>
        /// 名称,字数上限为12个汉字。
        /// </summary>
        public string brand_name { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 会员卡默认卡样
        /// </summary>
        public string background_pic_url { get; set; }

        /// <summary>
        /// 会员卡全等级卡样
        /// </summary>
        public List<Background_Pic_Url> background_pic_urls { get; set; }

        /// <summary>
        /// Code展示类型
        /// </summary>
        public string code_type { get; set; }

        /// <summary>
        /// 特权说明
        /// </summary>
        public string prerogative { get; set; }
        /// <summary>
        /// 支持积分
        /// </summary>
        public bool supply_bonus { get; set; }
        /// <summary>
        /// 积分详情页
        /// </summary>
        public string bonus_url { get; set; }
        /// <summary>
        /// 积分跳转小程序-小程序原始ID
        /// </summary>
        public string bonus_app_brand_user_name { get; set; }
        public string bonus_app_brand_pass { get; set; }

        ///// <summary>
        ///// 激活会员卡URL
        ///// </summary>
        //public string activate_url { get; set; }

        /// <summary>
        /// 跳转型开卡组件开卡后跳转外链地址
        /// </summary>
        public string wx_activate_after_submit_url { get; set; }

        /// <summary>
        /// 开卡组件Url
        /// </summary>
        public string ActivateUrl { get; set; }

        /// <summary>
        /// 激活会员卡url对应的小程序user_name，仅可跳转该公众号绑定的小程序
        /// </summary>
        public string activate_app_brand_user_name { get; set; }

        /// <summary>
        /// 激活会员卡url对应的小程序path
        /// </summary>
        public string activate_app_brand_pass { get; set; }

        /// <summary>
        /// 商场Logo
        /// </summary>
        public string logo_url { get; set; }

        /// <summary>
        /// 卡颜色
        /// </summary>
        public string color { get; set; }

        /// <summary>
        /// 使用提醒，字数上限为16个汉字。
        /// </summary>
        public string notice { get; set; }

        /// <summary>
        /// 使用说明，字数上限为1024个汉字。
        /// </summary>
        public string description { get; set; }

        /// <summary>
        /// 卡券中部居中的按钮，仅在卡券激活后且可用状态 时显示
        /// </summary>
        public string center_title { get; set; }
        /// <summary>
        /// 显示在入口下方的提示语 ， 仅在卡券激活后且可用状态时显示
        /// </summary>
        public string center_sub_title { get; set; }
        /// <summary>
        /// 卡券中部居中按钮的url ，仅在卡券激活后且可用状态时显示
        /// </summary>
        public string center_url { get; set; }
        /// <summary>
        /// 中部按钮跳转小程序-小程序原始ID
        /// </summary>
        public string center_app_brand_user_name { get; set; }
        /// <summary>
        /// 中部按钮跳转小程序-小程序路径
        /// </summary>
        public string center_app_brand_pass { get; set; }
        /// <summary>
        /// 中部按钮的系统控件内容
        /// </summary>
        public string center_sysfuncRes { get; set; }
        /// <summary>
        /// 是否开启中部按钮
        /// </summary>
        public bool is_center_enabled { get; set; }

        /// <summary>
        /// 支付配置
        /// </summary>
        public Pay_Info pay_info { get; set; }

        /// <summary>
        /// 自定义外链入口名称
        /// </summary>
        public string custom_url_name { get; set; }

        /// <summary>
        /// 自定义外链
        /// </summary>
        public string custom_url { get; set; }

        /// <summary>
        /// 自定义外链入口入口右侧的提示语
        /// </summary>
        public string custom_url_sub_title { get; set; }
        /// <summary>
        /// 自定义外链-小程序ID
        /// </summary>
        public string custom_app_brand_user_name { get; set; }
        /// <summary>
        /// 自定义外链-小程序路径
        /// </summary>
        public string custom_app_brand_pass { get; set; }

        /// <summary>
        /// 营销场景的自定义入口名称
        /// </summary>
        public string promotion_url_name { get; set; }

        /// <summary>
        /// 营销场景的自定义入口外链
        /// </summary>
        public string promotion_url { get; set; }

        /// <summary>
        /// 营销场景的自定义入口右侧提示
        /// </summary>
        public string promotion_url_sub_title { get; set; }

        public Custom_Cell custom_cell1 { get; set; }
        public Custom_Cell custom_cell2 { get; set; }
        public Custom_Cell custom_cell3 { get; set; }

        public Custom_Field custom_field1 { get; set; }
        public Custom_Field custom_field2 { get; set; }
        public Custom_Field custom_field3 { get; set; }
        public bool custom_field_level { get; set; }
        public string custom_field_level_url { get; set; }
        public string custom_field_level_appId { get; set; }
        //public string custom_field_level_appPath { get; set; }
        public bool custom_field_coupon { get; set; }
        public string custom_field_coupon_url { get; set; }
        public string custom_field_coupon_appId { get; set; }
        //public string custom_field_coupon_appPath { get; set; }
        public bool use_all_locations { get; set; }
        /// <summary>
        /// 使用日期，有效期的信息。
        /// </summary>
        public Date_Info date_info { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
    }
    public class Custom_Cell
    {
        public string name { get; set; }
        public string tips { get; set; }
        public string url { get; set; }
        public string app_brand_user_name { get; set; }
        public string app_brand_pass { get; set; }
        public string sysfuncRes { get; set; }
        public string sysfuncResName { get; set; }
    }
    public class Custom_Field
    {
        public bool enable { get; set; }
        public string name { get; set; }
        public byte? name_type { get; set; }
        public string url { get; set; }
        public string app_brand_user_name { get; set; }
        public string app_brand_pass { get; set; }
        public string sysfuncRes { get; set; }
        public string sysfuncResName { get; set; }
    }
    public class Background_Pic_Url
    {
        public long CardTypeID { get; set; }
        public string CardTypeName { get; set; }
        public string Photo { get; set; }
    }

    public class Date_Info
    {
        /// <summary>
        /// 使用时间的类型 支持固定时长有效类型 固定日期有效类型 永久有效类型( DATE_TYPE_PERMANENT)
        /// </summary>
        public string type { get; set; }
        /// <summary>
        /// type为DATE_TYPE_FIX_TIME_RANGE时专用， 表示起用时间。从1970年1月1日00:00:00至起用时间的秒数 （ 东八区时间,UTC+8，单位为秒 ）
        /// </summary>
        public string begin_timestamp { get; set; }
        /// <summary>
        /// 	type为DATE_TYPE_FIX_TERM_RANGE时专用，表示结束时间 （ 东八区时间,UTC+8，单位为秒 ）
        /// </summary>
        public string end_timestamp { get; set; }
        /// <summary>
        /// 	type为DATE_TYPE_FIX_TERM时专用，表示自领取后多少天内有效，领取后当天有效填写0（单位为天）
        /// </summary>
        public int fixed_term { get; set; }
        /// <summary>
        /// type为DATE_TYPE_FIX_TERM时专用，表示自领取后多少天开始生效。（单位为天）
        /// </summary>
        public int fixed_begin_term { get; set; }
    }

    public class Pay_Info
    {
        public Swipe_Card swipe_card { get; set; }
    }

    /// <summary>
    /// 刷卡功能结构体，包含is_swipe_card字段
    /// </summary>
    public class Swipe_Card
    {
        public bool is_swipe_card { get; set; }
        //public bool is_pay_and_qrcode { get; set; }
    }
}
