using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.WeiXin
{
    /// <summary>
    /// 开卡字段类型
    /// </summary>
    public enum WeiXinEnumMemberCard_CommonField_NameType
    {
        [Description("手机号")]
        USER_FORM_INFO_FLAG_MOBILE,
        [Description("性别")]
        USER_FORM_INFO_FLAG_SEX,
        [Description("姓名")]
        USER_FORM_INFO_FLAG_NAME,
        [Description("生日")]
        USER_FORM_INFO_FLAG_BIRTHDAY,
        [Description("身份证号码")]
        USER_FORM_INFO_FLAG_IDCARD,
        [Description("邮箱")]
        USER_FORM_INFO_FLAG_EMAIL,
        //暂时不支持的一些类型
        //USER_FORM_INFO_FLAG_LOCATION,
        //USER_FORM_INFO_FLAG_EDUCATION_BACKGRO,
        //USER_FORM_INFO_FLAG_INDUSTRY,
        //USER_FORM_INFO_FLAG_INCOME,
        //USER_FORM_INFO_FLAG_HABIT
    }
    /// <summary>
    /// Code展示类型
    /// </summary>
    public enum WeiXinEnumMemberCard_Code_Type
    {
        CODE_TYPE_NONE,
        CODE_TYPE_ONLY_BARCODE,
        CODE_TYPE_BARCODE,
        CODE_TYPE_ONLY_QRCODE,
        CODE_TYPE_QRCODE,
        CODE_TYPE_TEXT
    }
}
