using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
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
        /// 是否有猫酷登录密码
        /// </summary>
        public bool HaveAppPassword { get; set; }

        /// <summary>
        /// 新用户注册说明
        /// </summary>
        public string UseRegDesc { get; set; }
        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredFieldsList { get; set; }

        /// <summary>
        /// 个人资料字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> ProfileFieldsList { get; set; }

        /// <summary>
        /// 绑卡必填字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> MustFieldsList { get; set; }

        /// <summary>
        /// 开卡字段关联数据
        /// </summary>
        public List<MallCardOptionsCModel> MallCardOptionsList { get; set; }

        /// <summary>
        /// 完善个人资料页文案
        /// </summary>
        public string CompleteMaterialDesc { get; set; }

        /// <summary>
        /// 登录方式
        /// </summary>
        public List<LoginType> LoginType { get; set; }

        ///// <summary>
        ///// 会员卡使用说明
        ///// </summary>
        //public string CardUseDesc { get; set; }
        /// <summary>
        /// 是否支持换绑会员卡
        /// </summary>
        public bool IsChangeMallCard { get; set; }
       
        /// <summary>
        /// 是否支持会员卡开卡
        /// </summary>
        public bool IsOpenCard { get; set; }
        /// <summary>
        /// 是否支持会员卡绑卡功能
        /// </summary>
        public bool IsBingCard { get; set; }
        /// <summary>
        /// 微信中是否默认开卡
        /// </summary>
        public bool IsWXOpenCard { get; set; }
        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// 是否开启会员卡自动降级
        /// </summary>
        public bool IsCardAutoDegrade { get; set; }
        /// <summary>
        /// 是否注册即开卡
        /// </summary>
        public bool IsRegisterOpenCard { get; set; }
        /// <summary>
        /// 是否使用第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }
        /// <summary>
        /// CRM类型（1：mallcoocrm，2：第三方crm，3：mallcoo集团crm）
        /// </summary>
        public int CRMType { get; set; }
        /// <summary>
        /// 允许修改开卡字段
        /// </summary>
        public bool IsModifyFields { get; set; }
        /// <summary>
        /// 是否是默认用户协议内容
        /// </summary>
        public bool IsDefaultUserAgreementContent { get; set; }
        ///// <summary>
        ///// 用户协议自定义文案
        ///// </summary>
        //public string UserAgreementDiyDesc { get; set; }

        /// <summary>
        /// 用户协议版本 0:标准版，1：自定义文案
        /// </summary>
        public int UserAgreementVersion { get; set; }
        /// <summary>
        /// 绑卡查询类型
        /// </summary>
        public BindSearchType BindSearchType { get; set; }
        /// <summary>
        /// 是否支持用户注销账号
        /// </summary>
        public bool IsUserAccountLogout { get; set; }

        ///// <summary>
        ///// 用户协议内容
        ///// </summary>
        //public string UserAgreementContent { get; set; }

        ///// <summary>
        ///// 注册成功提示文案
        ///// </summary>
        //public string RegisterSuccessTip { get; set; }

        ///// <summary>
        ///// 开卡成功提示文案
        ///// </summary>
        //public string OpenSuccsessTip { get; set; }

        /// <summary>
        /// 会员升降级规则财年开始时间（月份）
        /// </summary>
        public int FiscalStartMonth { get; set; }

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

        /// <summary>
        /// 字段英文名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public Mc.ClientUser.Enum.OpenMallCardField OpenMallCardField { get; set; }

        /// <summary>
        /// 中文说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 输入类型
        /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
        /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
        /// Number数字类型|9，图片类|10，密码|11，省市区|12，车牌号|13，多选类（CheckBox）|14
        /// </summary>
        public MallCardFieldsType Type { get; set; }

        /// <summary>
        /// 占位提示
        /// </summary>
        public string PlaceHolder { get; set; }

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
    }
    #endregion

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

    #region GET
    public class MallCardSettingGetRequest : RequestModel,ISearchKey
    {
        public long MallID { get; set; }

        public SNSType SNSType { get; set; }
        /// <summary>
        /// (1:云单商场2:第三方CRM;3:云集团版CRM; 4:私有化集团版2.0; 5:私有化集团版3.0)
        /// </summary>
        public int CRMType { get; set; }

        /// <summary>
        /// 包含未在C端显示的字段
        /// </summary>
        public bool? IncludeUnDiplay { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class MallCardSettingResponse : ResponseModel<MallCardSettingCModel>
    {

    }

    public class MallCardFieldsSettingResponse:ResponseModel<List<MallCardFieldsSettingCModel>>
    {

    }
    #endregion

    #region POST
    public class MallCardSettingPostRequest : RequestModel
    {
        public MallCardSettingCModel MallCardSettingCModel { get; set; }
    }
    #endregion

    public class MallCardSettingForOpenCModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> RequiredFieldsList { get; set; }

        /// <summary>
        /// 个人资料字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> ProfileFieldsList { get; set; }

        /// <summary>
        /// 绑卡必填字段列表
        /// </summary>
        public List<MallCardFieldsSettingCModel> MustFieldsList { get; set; }

        /// <summary>
        /// 开卡字段关联数据
        /// </summary>
        public List<MallCardOptionsCModel> MallCardOptionsList { get; set; }
    }

    public class MallCardSettingForOpenRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class MallCardSettingForOpenResponse : ResponseModel<MallCardSettingForOpenCModel>
    {

    }
}
