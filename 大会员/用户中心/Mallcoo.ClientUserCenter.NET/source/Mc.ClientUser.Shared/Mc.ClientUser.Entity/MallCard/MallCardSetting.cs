#if Mc_ClientUser_Entity
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 商场会员卡相关配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCardSetting : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 集团商场id
        /// </summary>
        public long? MallGroupID { get; set; }

        #region 配置

        /// <summary>
        /// 是否使用第三方会员卡
        /// </summary>
        public bool IsThirdCRM { get; set; }
        /// <summary>
        /// CRM类型（1：mallcoocrm(云单商场)，2：本地第三方crm，3：mallcoo集团crm2.0,4:本地mallcoocrm(2.0)5:本地mallcoocrm(3.0),6:mallcoo集团crm3.0）
        /// </summary>
        public int CRMType { get; set; }

        /// <summary>
        /// 是否有猫酷登录密码
        /// </summary>
        public bool HaveAppPassword { get; set; }
        /// <summary>
        /// 登录方式
        /// </summary>
        public List<LoginType> LoginType { get; set; }

        /// <summary>
        /// 会员卡使用说明
        /// </summary>
        public string CardUseDesc { get; set; }
        /// <summary>
        /// 新用户注册说明
        /// </summary>
        public string UseRegDesc { get; set; }
        /// <summary>
        /// 是否支持会员卡解除绑定（此字段2.0发布后废弃）
        /// </summary>
        public bool IsUnbindMallCard { get; set; }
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
        public bool IsBingMallCard { get; set; }
        /// <summary>
        /// 微信中是否默认开卡
        /// </summary>
        public bool IsWXOpenCard { get; set; }
        /// <summary>
        /// 微信是否默认生成用户
        /// </summary>
        public bool IsWXCreatUser { get; set; }
        /// <summary>
        /// 是否支持merge积分
        /// </summary>
        public bool IsMergeBonus { get; set; }
        /// <summary>
        /// 是否注册即开卡
        /// </summary>
        public bool IsRegisterOpenCard { get; set; }
        /// <summary>
        /// 允许修改开卡字段
        /// </summary>
        public bool IsModifyFields { get; set; }
        /// <summary>
        /// 是否是默认用户协议内容
        /// </summary>
        public bool IsDefaultUserAgreementContent { get; set; }

        /// <summary>
        /// 用户协议内容
        /// </summary>
        public string UserAgreementContent { get; set; }

        /// <summary>
        /// 用户协议自定义文案
        /// </summary>
        public string UserAgreementDiyDesc { get; set; }

        /// <summary>
        /// 用户协议版本
        /// </summary>
        public int UserAgreementVersion { get; set; }

        /// <summary>
        /// 会员升降级规则财年开始时间（月份）
        /// </summary>
        public int FiscalStartMonth { get; set; }
        /// <summary>
        /// 绑卡查询类型
        /// </summary>
        public BindSearchType BindSearchType { get; set; }
        /// <summary>
        /// 是否支持用户注销账号
        /// </summary>
        public bool IsUserAccountLogout { get; set; }
        #endregion

        /// <summary>
        /// 开卡字段列表
        /// </summary>
        public List<MallCardFieldsSetting> RequiredFieldsList { get; set; }

        /// <summary>
        /// 个人资料字段列表
        /// </summary>
        public List<MallCardFieldsSetting> ProfileFieldsList { get; set; }

        /// <summary>
        /// 绑卡必填字段列表
        /// </summary>
        public List<MallCardFieldsSetting> MustFieldsList { get; set; }

        /// <summary>
        /// 完善个人资料页文案
        /// </summary>
        public string CompleteMaterialDesc { get; set; }

        #region 卡号配置
        /// <summary>
        /// 是否使用卡号默认配置
        /// </summary>
        public bool IsCardNoDefault { get; set; }
        /// <summary>
        /// 自定义会员卡前缀
        /// </summary>
        public string CardNoPre { get; set; }
        /// <summary>
        /// 卡号数字部分长度
        /// </summary>
        public int CardNoLength { get; set; }

        #endregion

        #region 条形二维码展示方式
        /// <summary>
        /// old 条形二维码展示方式|废弃
        /// </summary>
        public bool IsDisplayDefault { get; set; }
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
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// 是否开启会员卡自动降级
        /// </summary>
        public bool IsCardAutoDegrade { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 注册成功提示文案
        /// </summary>
        public string RegisterSuccessTip { get; set; }

        /// <summary>
        /// 开卡成功提示文案
        /// </summary>
        public string OpenSuccsessTip { get; set; }

        /// <summary>
        /// C端升降级攻略页面类型，0代表无，1代表标准页面，2代表自定义页面
        /// </summary>
        public int StrategyType { get; set; }

        /// <summary>
        /// C端升降级攻略页面URL
        /// </summary>
        public string StrategyURL { get; set; }

        /// <summary>
        /// 全渠道下生效
        /// </summary>
        public bool? IsGlobalMobileAllChannel { get; set; }

        public MallCardSetting()
        {
            FiscalStartMonth = 1;
            HaveAppPassword = true;
            IsMergeBonus = true;
            IsDefaultUserAgreementContent = false;
            IsWXCreatUser = false;
            IsModifyFields = true;

            IsCardNoDefault = true;
            IsDisplayDefault = true;
            BindSearchType = BindSearchType.BindCard;
            UserAgreementVersion = 0;

            CRMType = 1;
        }
    }

    ///// <summary>
    ///// 字段设置
    ///// </summary>
    //[BsonIgnoreExtraElements]
    //public class MallCardFieldsSetting : IAutoIncr<long>
    //{
    //    /// <summary>
    //    /// ID
    //    /// </summary>
    //    [BsonId]
    //    public long ID { get; set; }

    //    /// <summary>
    //    /// 字段(开卡字段配置模块出来后 废弃)
    //    /// </summary>
    //    [Obsolete]
    //    public MallCardFields Field { get; set; }

    //    /// <summary>
    //    /// 字段英文名称
    //    /// </summary>
    //    public string Name { get; set; }

    //    public OpenMallCardField OpenMallCardField { get; set; }

    //    /// <summary>
    //    /// 中文说明
    //    /// </summary>
    //    public string Desc { get; set; }

    //    /// <summary>
    //    /// 输入类型
    //    /// Text单行文本输入框|1,Area多行文本输入框|2,Suggest输入框|3,Radiobutton单选钮|4,
    //    /// Checkbox复选框|5,Datepicker日期类型|6,Dropdownbox下拉框|7,Linkeddropdownbox联动下拉框|8,
    //    /// Number数字类型|9
    //    /// </summary>
    //    public MallCardFieldsType Type { get; set; }

    //    /// <summary>
    //    /// 图标
    //    /// </summary>
    //    public string Icon { get; set; }

    //    /// <summary>
    //    /// 占位提示
    //    /// </summary>
    //    public string PlaceHolder { get; set; }

    //    /// <summary>
    //    /// 字段最小长度，默认为0的时候不做判断
    //    /// </summary>
    //    public int MinLength { get; set; }

    //    /// <summary>
    //    /// 字段最大长度，默认为0的时候不做判断
    //    /// </summary>
    //    public int MaxLength { get; set; }

    //    /// <summary>
    //    /// 是否为开卡字段
    //    /// </summary>
    //    public bool IsCard { get; set; }

    //    /// <summary>
    //    /// 是否必选字段
    //    /// </summary>
    //    public bool IsMust { get; set; }

    //    /// <summary>
    //    /// 是否可修改
    //    /// </summary>
    //    public bool IsModify { get; set; }

    //    /// <summary>
    //    /// 排序
    //    /// </summary>
    //    public int Sort { get; set; }

    //    public MallCardFieldsSetting() { }

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    /// <param name="field"></param>
    //    /// <param name="type"></param>
    //    /// <param name="length"></param>
    //    public MallCardFieldsSetting(MallCardFieldsType type, string placeHolder = "", int minLength = 0, int maxLength = 0)
    //    {
    //        Type = type;
    //        PlaceHolder = placeHolder;
    //        MinLength = minLength;
    //        MaxLength = maxLength;
    //    }
    //}
}
