using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;

namespace Mc.Mall.Enum
{
    public enum PromotionSignFieldType
    {
        /// <summary>
        /// 姓名
        /// </summary>
        [Description("姓名")]
        UserName,

        /// <summary>
        /// 性别*
        /// </summary>
        [Description("性别")]
        Gender,

        /// <summary>
        /// 手机号
        /// </summary>
        [Description("手机号")]
        Mobile,

        /// <summary>
        /// 邮箱
        /// </summary>
        [Description("邮箱")]
        Email,

        /// <summary>
        /// 报名理由*
        /// </summary>
        [Description("报名理由")]
        SignUpReason,

        /// <summary>
        /// 同行人数
        /// </summary>
        [Description("同行人数")]
        CompanionCount,

        /// <summary>
        /// 邀请码
        /// </summary>
        [Description("邀请码")]
        InviteCode,

        /// <summary>
        /// 推荐人
        /// </summary>
        [Description("推荐人")]
        Reference,

        /// <summary>
        /// 身份证
        /// </summary>
        [Description("身份证")]
        IDNum,

        /// <summary>
        /// 年龄
        /// </summary>
        [Description("年龄")]
        Age,

        /// <summary>
        /// 生日
        /// </summary>
        [Description("生日")]
        Birthday,

        /// <summary>
        /// 学历*
        /// </summary>
        [Description("学历")]
        Education,

        /// <summary>
        /// 职业*
        /// </summary>
        [Description("职业")]
        Business,

        /// <summary>
        /// 星座
        /// </summary>
        [Description("星座")]
        Constellation,

        /// <summary>
        /// 活动喜好*
        /// </summary>
        [Description("活动喜好")]
        ActiveInterest,

        /// <summary>
        /// 关注信息*
        /// </summary>
        [Description("关注信息")]
        FocusInfo,

        /// <summary>
        /// 业余爱好*
        /// </summary>
        [Description("业余爱好")]
        Hobby,

        /// <summary>
        /// 购物喜好*
        /// </summary>
        [Description("购物喜好")]
        ShoppingInterest,

        /// <summary>
        /// 收入*
        /// </summary>
        [Description("收入")]
        Income,

        // <summary>
        /// 婚姻状况*
        /// </summary>
        [Description("婚姻状况")]
        Marital,

        /// <summary>
        /// 是否有子女*
        /// </summary>
        [Description("是否有子女")]
        HasChildren,

        /// <summary>
        /// 子女个数
        /// </summary>
        [Description("子女个数")]
        ChildrenCount,

        /// <summary>
        /// 省市区
        /// </summary>
        [Description("省市区")]
        Province,

        /// <summary>
        /// 家庭成员个数*
        /// </summary>
        [Description("家庭成员个数")]
        FamilyMemberCount,

        /// <summary>
        /// 详细地址
        /// </summary>
        [Description("详细地址")]
        Address,

        /// <summary>
        /// 接收信息方式*
        /// </summary>
        [Description("接收信息方式")]
        AcceptInfoType,

        /// <summary>
        /// 是否接受邮递*
        /// </summary>
        [Description("是否接受邮递")]
        IsPostal,

        /// <summary>
        /// 交通工具*
        /// </summary>
        [Description("交通工具")]
        Conveyance,

        /// <summary>
        /// 车牌号
        /// </summary>
        [Description("车牌号")]
        CarNO,

        /// <summary>
        /// 微信号
        /// </summary>
        [Description("微信号")]
        Wechat,

        /// <summary>
        /// 第三方卡号
        /// </summary>
        [Description("第三方卡号")]
        ThirdCardNo,

        /// <summary>
        /// 留言
        /// </summary>
        [Description("留言")]
        Message,


        ///// <summary>
        ///// 现居地
        ///// </summary>
        //[Description("现居地")]
        //Residence,
    }
}
