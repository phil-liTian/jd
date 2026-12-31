using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 开卡字段
    /// </summary>
    public class MallCardSettingCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// App注册时是否需要手机验证码
        /// </summary>
        public bool IsNeedCheckMobile { get; set; }

        /// <summary>
        /// 是否支持换绑会员卡
        /// </summary>
        public bool IsChangeMallCard { get; set; }

        #region 配置
        /// <summary>
        /// 会员卡是否有密码
        /// </summary>
        public int? HavePassword { get; set; }

        /// <summary>
        /// 会员卡支付是否需要密码
        /// </summary>
        public bool CardPayHavePassword { get; set; }

        /// <summary>
        /// 是否有猫酷登录密码
        /// </summary>
        public bool HaveAppPassword { get; set; }

        /// <summary>
        /// 获取会员信息字段(Mobile手机号|1,IDNo身份证号|2,MobileAndIDNo手机号和身份证号|3)
        /// </summary>
        //public int GetMemberInfoField { get; set; }

        /// <summary>
        /// 登录方式
        /// </summary>
        public List<int> LoginType { get; set; }

        /// <summary>
        /// 绑卡方式 true|是否是选卡绑定，false|填
        /// </summary>
        public int? IsSelCardToBind { get; set; }
        /// <summary>
        /// 是否支持会员卡解除绑定
        /// </summary>
        public bool IsUnbindMallCard { get; set; }

        /// <summary>
        /// 是否注册即开卡
        /// </summary>
        public bool IsRegisterOpenCard { get; set; }

        /// <summary>
        /// 是否使用第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }

        /// <summary>
        /// 是否支持会员卡开卡
        /// </summary>
        public bool IsOpenCard { get; set; }

        /// <summary>
        /// 是否支持会员卡绑卡功能
        /// </summary>
        public bool IsBindCard { get; set; }
        public bool IsBingCard { get; set; }

        /// <summary>
        /// 是否默认开卡（目前应用场景微信中）
        /// </summary>
        public bool IsAutoOpenCard { get; set; }

        /// <summary>
        /// 二维码及条形码的展示方式（1、当前形势；2、重新调用接口生成二维码）
        /// </summary>
        public bool IsCodeCustom { get; set; }

        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }

        /// <summary>
        /// 是否显示图形验证码
        /// </summary>
        public bool IsRegVerifiCode { get; set; }
        /// <summary>
        /// 是否显示平台图形验证码
        /// </summary>
        public bool IsRegVerifiCodePlat { get; set; }
        /// <summary>
        /// 是否支持用户注销账号
        /// </summary>
        public bool IsUserAccountLogout { get; set; }
        #endregion

        /// <summary>
        /// 新用户注册说明
        /// </summary>
        public string UseRegDesc { get; set; }

        /// <summary>
        /// 注册即开卡
        /// </summary>
        public string Html { get; set; }

        /// <summary>
        /// 完善个人信息
        /// </summary>
        public string HtmlSingle { get; set; }

        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredFieldsList { get; set; }

        /// <summary>
        /// 绑卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> BindCardFieldsList { get; set; }

        /// <summary>
        /// 是否有绑卡字段
        /// </summary>
        public bool HaveBindCardFieldsList { get; set; }

        ///// <summary>
        ///// 开卡选填字段列表
        ///// </summary>
        //public List<MallCardFieldsSettingCModel> OptionalFieldsList { get; set; }

        ///// <summary>
        ///// 开卡必填和选填字段列表
        ///// </summary>
        //public List<MallCardFieldsSettingCModel> ALLFieldsList { get; set; }

        /// <summary>
        /// 开卡字段关联数据
        /// </summary>
        public List<MallCardOptionsCModel> MallCardOptionsList { get; set; }

        /// <summary>
        /// 个人资料字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> ProfileFieldsList { get; set; }

        /// <summary>
        /// 会员字段值（exp：完善个人信息显示的值）
        /// </summary>
        public List<MallCardValuesCModel> MallCardValuesList;

        /// <summary>
        /// 完善个人资料页文案
        /// </summary>
        public string CompleteMaterialDesc { get; set; }

        /// <summary>
        /// 用户协议内容
        /// </summary>
        public string UserAgreementContent { get; set; }

        /// <summary>
        /// 是否使用默认模板内容
        /// </summary>
        public bool IsDefaultUserAgreementContent { get; set; }
        /// <summary>
        /// 是否默认选中用户协议
        /// </summary>
        public bool IsDefultCheckedUserAgreement { get; set; }
        /// <summary>
        /// 用户协议自定义文案
        /// </summary>
        public string UserAgreementDiyDesc { get; set; }

        /// <summary>
        /// 用户协议版本 0:标准版，1：自定义文案
        /// </summary>
        public int UserAgreementVersion { get; set; }
        /// <summary>
        /// 用户协议名称
        /// </summary>
        public string UserAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议名称
        /// </summary>
        public string PrivacyAgreementName { get; set; }
        /// <summary>
        /// 用户隐私协议内容
        /// </summary>
        public string PrivacyAgreementContent { get; set; }

        /// <summary>
        /// 用户协议版本 0：不展示用户协议；1：标准版用户协议；2：自定义文案
        /// </summary>
        public int UserAgreementVer { get; set; }

        /// <summary>
        /// 注册成功提示文案
        /// </summary>
        public string RegisterSuccessTip { get; set; }

        /// <summary>
        /// 开卡成功提示文案
        /// </summary>
        public string OpenSuccsessTip { get; set; }

        /// <summary>
        /// 绑卡查询类型
        /// </summary>
        public BindSearchType BindSearchType { get; set; }

        #region 是否支持国际手机号
        /// <summary>
        /// 是否支持国际手机号
        /// </summary>
        public bool IsInternationalMobileNumber { get; set; }
        /// <summary>
        /// 国际手机代码集合
        /// </summary>
        public List<string> InternationalMobileCodeList { get; set; }
        #endregion

        #region {条形二维码配置}
        /// <summary>
        /// new 条形二维码展示方式
        /// </summary>
        public CodeDisplayMode CodeDisplayMode { get; set; }
        /// <summary>
        /// 是否刷新(条形二维码刷新方式)
        /// </summary>
        public bool IsCodeRefresh { get; set; }
        /// <summary>
        /// 条形二维码自动刷新数(秒)
        /// </summary>
        public int CodeActiveRefreshNumber { get; set; }
        #endregion

        /// <summary>
        /// C端升降级攻略页面类型，0代表无，1代表标准页面，2代表自定义页面
        /// </summary>
        public int StrategyType { get; set; }

        /// <summary>
        /// C端升降级攻略页面URL
        /// </summary>
        public string StrategyURL { get; set; }
    }

    /// <summary>
    /// 会员选项值（exp：完善个人信息显示的值）
    /// </summary>
    public class MallCardValuesCModel
    {
        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 会员选项值
        /// </summary>
        public string Value;

    }
    /// <summary>
    /// 开卡字段关联数据
    /// </summary>
    public class MallCardOptionsCModel
    {
        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 字段关联数据
        /// </summary>
        public Dictionary<string, string> OptionsRelations { get; set; }
    }

    public class ReturnFieldCModel
    {
        public string FieldName { get; set; }
        public int FieldType { get; set; }
    }

    #region 字段设置 MallCardFieldsSettingCModel
    /// <summary>
    /// 字段设置
    /// </summary>
    public class MallCardFieldsSettingCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 字段
        /// </summary>
        public MallCardFieldsCModel Field { get; set; }
        public List<OptionsRelationsCModel> OptionsRelationsCModel { get; set; }

        /// <summary>
        /// 显示的ID名称
        /// </summary>
        public OpenMallCardField OpenMallCardField { get; set; }

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }

        /// <summary>
        /// 显示值
        /// </summary>
        public string Value { get; set; }

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
        /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
        /// Number数字类型|9，图片类|10，密码|11，省市区|12，车牌号|13，多选类（CheckBox）|14
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 字段最小长度，默认为0的时候不做判断
        /// </summary>
        public int MinLength { get; set; }

        /// <summary>
        /// 字段最大长度，默认为0的时候不做判断
        /// </summary>
        public int MaxLength { get; set; }

        /// <summary>
        /// 是否为开卡字段
        /// </summary>
        public bool IsCard { get; set; }

        /// <summary>
        /// 是否必选字段
        /// </summary>
        public bool IsMust { get; set; }

        /// <summary>
        /// 是否可修改
        /// </summary>
        public bool IsModify { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 是否预留
        /// </summary>
        public bool IsPre { get; set; }
        /// <summary>
        /// 是否在C端显示
        /// </summary>
        public bool IsDisplay { get; set; }
        /// <summary>
        /// 是否有默认值
        /// </summary>
        public bool IsDefaultValue { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public string DefaultValue { get; set; }

        public bool Encrypted { get; set; }

    }
    #endregion

    public class OptionsRelationsCModel
    {
        /// <summary>
        /// ID 
        /// </summary>
        public string ID;
        /// <summary>
        /// 名称
        /// </summary>
        public string Name;
        /// <summary>
        /// 是否选中
        /// </summary>
        public int Status;
    }

    #region 会员卡必填、选填、完善信息字段 MallCardFieldsCModel
    /// <summary>
    /// 会员卡必填、选填、完善信息字段
    /// </summary>
    public class MallCardFieldsCModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public string _id;

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc;

        /// <summary>
        /// 排序
        /// </summary>
        public int Sort;
    }
    #endregion

    public class MallCardSettingResponse : ResponseModel<MallCardSettingCModel>
    {

    }

    #region 是否需要获取openid
    public class IsWXCreatUserResponse : ResponseModel<bool>
    {

    }
    #endregion


    #region GET
    public class MallCardSettingGetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// SNS网站类别
        /// </summary>
        public SNSType SNSType { get; set; }

        /// <summary>
        /// 绑卡、换绑
        /// </summary>
        public BindSearchType? BindSearchType { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion
}
