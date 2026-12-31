using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.ClientUser.WebApi.TDIdentify.Model
{
    /// <summary>
    /// 身份风险验证结果
    /// </summary>
    public class FraudIdentityRequest
    {
        /// <summary>
        /// 【TD 分配】
        /// 渠道标识
        /// </summary>
        public string channel { get; set; }

        /// <summary>
        /// 【待确认】
        /// 会话ID
        /// 会话 ID 是网站服务器为特定用户在访问期间分配的唯一标识，通常可以用 Cookie、表单字段或 URL 的形式存储
        /// </summary>
        public string session_id { get; set; }

        /// <summary>
        /// 【业务判断】
        /// 风险验证时的业务节点，枚举值：register：注册 login：登录 modify：个人信息变更
        /// </summary>
        public string decision_event { get; set; }

        /// <summary>
        /// 【业务判断】
        /// 业务真实发生时间
        /// 符合 ISO 8601 标准，格式 YYYY-MM-DDTHH:mm:ss.sssZ ，例如 2021-10-12T14:20:50.521+07:00
        /// </summary>
        public string event_time { get; set; }

        /// <summary>
        /// 【待确认】 如果是UID的话，在注册阶段是没有UID，但是是要求必填的
        /// account_id
        /// </summary>
        public string account_id { get; set; }

        /// <summary>
        /// 终端信息
        /// </summary>
        public Terminal terminal { get; set; }

        /// <summary>
        /// 扩展字段，注册和登录不需要
        /// </summary>
        public Ext ext { get; set; }

        /// <summary>
        /// 业务事件信息
        /// </summary>
        public EventDetail event_detail { get; set; }
    }
    /// <summary>
    /// 终端信息
    /// </summary>
    public class Terminal
    {
        /// <summary>
        /// 【前端提供】
        /// 终端设备信息凭证
        /// </summary>
        public string black_box { get; set; }

        /// <summary>
        /// 【前端提供】
        /// 公网 IP 地址，条件必须：如果 black_box 不存在则必须
        /// </summary>
        public string ip { get; set; }
    }

    /// <summary>
    /// 业务事件信息
    /// </summary>
    public class EventDetail
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public Account account { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public Profile profile { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public Invite invite { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Account
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public string account_id { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string register_time { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string login_time { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public Phone phone { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string email { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Phone
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public int country_code { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string phone_number { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Profile
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public Person person { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public Address address { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string education { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string profession { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public AnnualIncome annual_income { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Person
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public Name name { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string sex { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string birthdate { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Name
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public string first_name { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string middle_name { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string last_name { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string nickname { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Address
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public string country { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string region { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string city { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string district { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string detail { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string zip_code { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class AnnualIncome
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public string currency { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public int amount_local { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public int amount_usd { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public int amount_cny { get; set; }
    }

    /// <summary>
    /// 待补充
    /// </summary>
    public class Invite
    {
        /// <summary>
        /// 待补充
        /// </summary>
        public string inviter_id { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public Phone inviter_phone { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string invite_code { get; set; }

        /// <summary>
        /// 待补充
        /// </summary>
        public string invite_medium { get; set; }
    }

    /// <summary>
    /// 约定的扩展字段
    /// </summary>
    public class Ext
    {
        /// <summary>
        /// 会员昵称
        /// </summary>
        public string ext_account_nickname { get; set; }

        /// <summary>
        /// 会员生日
        /// </summary>
        public string ext_account_birthday { get; set; }

    }
}
