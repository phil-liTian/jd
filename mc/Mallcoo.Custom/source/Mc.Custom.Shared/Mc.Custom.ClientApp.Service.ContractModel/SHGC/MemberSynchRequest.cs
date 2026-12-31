using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.SHGC
{
    /// <summary>
    /// 上海广场
    /// 会员信息同步请求参数
    /// </summary>
    public class MemberSynchRequest
    {
        /// <summary>
        /// 会员来源，2 猫酷【必填】
        /// </summary>
        public string member_source { get; set; }
        /// <summary>
        /// 数据类型，1新增，2更新【必填】
        /// </summary>
        public string data_type { get; set; }
        /// <summary>
        /// 项目号，香溢精彩天地1013【必填】
        /// </summary>
        public string pid { get; set; }
        /// <summary>
        /// 会员表的唯一标识id【必填】
        /// </summary>
        public long outside_id { get; set; }
        /// <summary>
        /// 会员ID（同会员卡号）【必填】
        /// </summary>
        public string uid { get; set; }
        /// <summary>
        /// 会员卡号【必填】
        /// </summary>
        public string vip_code { get; set; }
        /// <summary>
        /// 电子卡号
        /// </summary>
        public string vip_electronic_no { get; set; }
        /// <summary>
        /// 会员等级
        /// </summary>
        public string grade_code { get; set; }
        /// <summary>
        /// 会员类型，1普通会员/2员工卡/3团购卡
        /// </summary>
        public string vip_type { get; set; }
        /// <summary>
        /// 渠道限制，1 全部/ 2 线下注册店
        /// </summary>
        public string vip_channel { get; set; }
        /// <summary>
        /// 会员图片地址
        /// </summary>
        public string vip_pict { get; set; }
        /// <summary>
        /// 会员手机号
        /// </summary>
        public string vip_phone { get; set; }
        /// <summary>
        /// 证件号码（证件类型），0身份证/1其他【必填】
        /// </summary>
        public string vip_id_number_type { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
        public string vip_id_number { get; set; }
        /// <summary>
        /// 会员名称
        /// </summary>
        public string vip_name { get; set; }
        /// <summary>
        /// 会员昵称
        /// </summary>
        public string vip_nickname { get; set; }
        /// <summary>
        /// 民族
        /// </summary>
        public string vip_nation { get; set; }
        /// <summary>
        /// 性别，1 男/2 女/3其它
        /// </summary>
        public string vip_sex { get; set; }
        /// <summary>
        /// 国籍
        /// </summary>
        public string vip_nationality { get; set; }
        /// <summary>
        /// 会员生日，yyyy-MM-dd
        /// </summary>
        public string vip_birthday { get; set; }
        /// <summary>
        /// 工作单位
        /// </summary>
        public string vip_workspace { get; set; }
        /// <summary>
        /// 会员邮箱
        /// </summary>
        public string vip_email { get; set; }
        /// <summary>
        /// 微信，接受联系方式(0 不接收/1 接收)
        /// </summary>
        public string vip_contact_wechat { get; set; }
        /// <summary>
        /// 电话，接受联系方式(0 不接收/1 接收)
        /// </summary>
        public string vip_contact_phone { get; set; }
        /// <summary>
        /// 短信，接受联系方式(0 不接收/1 接收)
        /// </summary>
        public string vip_contact_message { get; set; }
        /// <summary>
        /// Email，接受联系方式(0 不接收/1 接收)
        /// </summary>
        public string vip_contact_email { get; set; }
        /// <summary>
        /// 信件，接受联系方式(0 不接收/1 接收)
        /// </summary>
        public string vip_contact_letter { get; set; }
        /// <summary>
        /// 会员付费，1 免费 / 2 付费
        /// </summary>
        public string vip_charge { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string vip_car_no { get; set; }
        /// <summary>
        /// 通信地址
        /// </summary>
        public string vip_contact_address { get; set; }
        /// <summary>
        /// 邮编
        /// </summary>
        public string vip_zip_code { get; set; }
        /// <summary>
        /// 居住地址（省）编码
        /// </summary>
        public string vip_province { get; set; }
        /// <summary>
        /// 居住地址（市）编码
        /// </summary>
        public string vip_city { get; set; }
        /// <summary>
        /// 居住地址（区）编码
        /// </summary>
        public string vip_area { get; set; }
        /// <summary>
        /// 街道（小区）
        /// </summary>
        public string vip_street { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string vip_memo { get; set; }
        /// <summary>
        /// 状态，1 正常/ 2 冻结/3 注销【必填】
        /// </summary>
        public string vip_status { get; set; }
        /// <summary>
        /// 注册门店
        /// </summary>
        public string store_code { get; set; }
        /// <summary>
        /// 客户经理编号
        /// </summary>
        public int? vip_manager { get; set; }
        /// <summary>
        /// 注册渠道，1线下实体，2服务号，3小程序，4口碑，5H5，6支付宝，7WiFi注册
        /// </summary>
        public string channel_code { get; set; }
        /// <summary>
        /// 首次消费时间，yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string vip_first_consume_time { get; set; }
        /// <summary>
        /// 最近消费时间，yyyy-MM-dd HH:mm:ss
        /// </summary>
        public string vip_last_consume_time { get; set; }
        /// <summary>
        /// 会员注册时间，yyyy-MM-dd HH:mm:ss【必填】
        /// </summary>
        public string vip_registration_time { get; set; }
        /// <summary>
        /// 年度截止日期，yyyy-MM-dd
        /// </summary>
        public string vip_year_date { get; set; }
        /// <summary>
        /// 有效日期
        /// </summary>
        public string vip_effective_date { get; set; }
        /// <summary>
        /// 星座
        /// </summary>
        public string vip_constellation { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string vip_profession { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public string vip_income { get; set; }
        /// <summary>
        /// 职务
        /// </summary>
        public string vip_duty { get; set; }
        /// <summary>
        /// 文化程度
        /// </summary>
        public string vip_culture { get; set; }
        /// <summary>
        /// 血型
        /// </summary>
        public string vip_blood_type { get; set; }
        /// <summary>
        /// 累计总消费次数，数值
        /// </summary>
        public string sum_qty { get; set; }
        /// <summary>
        /// 年度消费次数，数值
        /// </summary>
        public string year_qty { get; set; }
        /// <summary>
        /// 累计消费金额，单位元
        /// </summary>
        public string sum_amount { get; set; }
        /// <summary>
        /// 年度消费金额，单位元
        /// </summary>
        public string year_amount { get; set; }
        /// <summary>
        /// 年度积分额,当前年度累计积分(1.自然年模式下到了指定日期自动将年度积分额清零,2.滚动年模式下,当前积分等于会员近12个月的积分累计)
        /// </summary>
        public string sum_member_points { get; set; }
        /// <summary>
        /// 当前积分额
        /// </summary>
        public string current_member_points { get; set; }
        /// <summary>
        /// 年度成长值
        /// </summary>
        public string sum_grow_value { get; set; }
        /// <summary>
        /// 当前成长值
        /// </summary>
        public string year_grow_value { get; set; }
    }
}
