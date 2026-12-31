using Mc.ClientUser.Entity.Bonus;
using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Service.ContractModel
{
    public class UserCModel
    {

        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Name { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }

        /// <summary>
        ///注册时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        //public DataSource Source { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 原始密码
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        ///新密码
        /// </summary>
        public string NewPwd { get; set; }
        /// <summary>
        /// 是否设置过密码
        /// </summary>
        public bool IsHasPwd { get; set; }

        /// <summary>
        /// 手机认证状态
        /// </summary>
        //public MobileVerStatus MobileVerStatus { get; set; }

        #region 微信用户使用字段
        /// <summary>
        /// 用户OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        #endregion

        #region 用户会员信息字段
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        [Obsolete("此字段废弃")]
        public GenderType Gender { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender_New { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        [Obsolete("此字段废弃")]
        public int Age { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age_New { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 身份证件号码
        /// </summary>
        public string IDNum { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        public Education? Education { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public Marital? Marital { get; set; }
        /// <summary>
        /// 是否有子女
        /// </summary>
        public HasChildren? HasChildren { get; set; }
        /// <summary>
        /// 子女个数
        /// </summary>
        [Obsolete("此字段废弃")]
        public int ChildrenCount { get; set; }
        /// <summary>
        /// 子女个数
        /// </summary>
        public int? ChildrenCount_New { get; set; }
        /// <summary>
        /// 省ID
        /// </summary>
        [Obsolete("此字段废弃")]
        public long ProvinceID { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Province { get; set; }
        /// <summary>
        /// 市ID
        /// </summary>
        [Obsolete("此字段废弃")]
        public long CityID { get; set; }
        /// <summary>
        /// 市
        /// </summary>
        [Obsolete("此字段废弃")]
        public string City { get; set; }
        /// <summary>
        ///区ID
        /// </summary>
        [Obsolete("此字段废弃")]
        public long DistrictsID { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Districts { get; set; }
        /// <summary>
        /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        /// </summary>
        public object ProvincialAreas { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string Business { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public Income? Income { get; set; }
        /// <summary>
        /// 交通工具
        /// </summary>
        public Conveyance? Conveyance { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        public string Wechat { get; set; }
        /// <summary>
        /// 推荐人
        /// </summary>
        public string Reference { get; set; }
        /// <summary>
        /// 邀请码
        /// </summary>
        public string InviteCode { get; set; }
        /// <summary>
        /// 业务爱好
        /// </summary>
        public List<Hobby> HobbyList { get; set; }
        /// <summary>
        /// 第三方卡号
        /// </summary>
        public string ThirdCardNo { get; set; }
        /// <summary>
        /// 是否接受邮递
        /// </summary>
        [Obsolete("此字段废弃")]
        public bool IsPostal { get; set; }

        /// <summary>
        /// 是否接受邮递
        /// </summary>
        public bool? IsPostal_New { get; set; }
        /// <summary>
        /// 关注信息
        /// </summary>
        public List<FocusInfo> FocusInfoList { get; set; }
        /// <summary>
        /// 接收信息方式
        /// </summary>
        public List<AcceptInfoType> AcceptInfoTypeList { get; set; }
        /// <summary>
        /// 购物喜好
        /// </summary>
        public List<ShoppingInterest> ShoppingInterestList { get; set; }
        /// <summary>
        /// 活动喜好
        /// </summary>
        public List<ActiveInterest> ActiveInterestList { get; set; }
        /// <summary>
        ///车牌号
        /// </summary>
        public string CarNO { get; set; }
        /// <summary>
        /// 证件类型
        /// </summary>
        public CredentialsType CredentialsType { get; set; }
        /// <summary>
        /// 证件号
        /// </summary>
        public string Credentials { get; set; }
        /// <summary>
        /// 子女生日1
        /// </summary>
        public DateTime? ChildrenBirthday1 { get; set; }
        /// <summary>
        /// 子女生日2
        /// </summary>
        public DateTime? ChildrenBirthday2 { get; set; }
        /// <summary>
        /// 子女生日3
        /// </summary>
        public DateTime? ChildrenBirthday3 { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 备用字段4
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 备用字段5
        /// </summary>
        public string Remark5 { get; set; }
        /// <summary>
        /// 备用字段6
        /// </summary>
        public string Remark6 { get; set; }
        /// <summary>
        /// 备用字段7
        /// </summary>
        public string Remark7 { get; set; }
        /// <summary>
        /// 备用字段8
        /// </summary>
        public string Remark8 { get; set; }
        /// <summary>
        /// 备用字段9
        /// </summary>
        public string Remark9 { get; set; }
        /// <summary>
        /// 备用字段10
        /// </summary>
        public string Remark10 { get; set; }
        /// <summary>
        /// 备用字段11
        /// </summary>
        public string Remark11 { get; set; }
        /// <summary>
        /// 备用字段12
        /// </summary>
        public string Remark12 { get; set; }
        /// <summary>
        /// 备用字段13
        /// </summary>
        public string Remark13 { get; set; }
        /// <summary>
        /// 备用字段14
        /// </summary>
        public string Remark14 { get; set; }
        /// <summary>
        /// 备用字段15
        /// </summary>
        public string Remark15 { get; set; }
        /// <summary>
        /// 备用字段16
        /// </summary>
        public string Remark16 { get; set; }
        /// <summary>
        /// 备用字段17
        /// </summary>
        public string Remark17 { get; set; }
        /// <summary>
        /// 备用字段18
        /// </summary>
        public string Remark18 { get; set; }
        /// <summary>
        /// 备用字段19
        /// </summary>
        public string Remark19 { get; set; }
        /// <summary>
        /// 备用字段20
        /// </summary>
        public string Remark20 { get; set; }
        #endregion

        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }

        /// <summary>
        /// 上次注销时间
        /// </summary>
        public DateTime? LastLoginOffTime { get; set; }

        /// <summary>
        /// 是否主注销过
        /// </summary>
        public bool IsLoginOffOnce { get; set; }
    }

    public class UserCModelForOpen
    {
        public long UID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 微信openid
        /// </summary>
        public string WXOPenID { get; set; }
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// mallcoo 会员ID
        /// </summary>
        public long CardID { get; set; }
        /// <summary>
        /// 第三方会员ID
        /// </summary>
        public string ThirdCardID { get; set; }

        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long CardTypeID { get; set; }
        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员积分（第三那方CRM非实时）
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 用户注册时间
        /// </summary>
        public DateTime? UserCreateTime { get; set; }
        /// <summary>
        /// 会员卡开卡时间
        /// </summary>
        public DateTime? MallCardApplyTime { get; set; }
        /// <summary>
        /// sns平台是否绑定
        /// </summary>
        public bool IsMallCardSNSBind { get; set; }

        #region 用户资料
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 年龄
        /// </summary> 
        public int? Age { get; set; }
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 身份证件号码
        /// </summary>
        public string IDNum { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        public Education? Education { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public Marital? Marital { get; set; }
        /// <summary>
        /// 是否有子女
        /// </summary>
        public HasChildren? HasChildren { get; set; }
        /// <summary>
        /// 子女个数
        /// </summary>
        public int? ChildrenCount { get; set; }
        /// <summary>
        /// 省ID
        /// </summary>
        public long ProvinceID { get; set; }
        /// <summary>
        /// 省
        /// </summary>
        public string Province { get; set; }
        /// <summary>
        /// 市ID
        /// </summary>
        public long CityID { get; set; }
        /// <summary>
        /// 市
        /// </summary>        
        public string City { get; set; }
        /// <summary>
        ///区ID
        /// </summary>
        public long DistrictsID { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string Districts { get; set; }
        /// <summary>
        /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        /// </summary>
        public object ProvincialAreas { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string Business { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public Income? Income { get; set; }
        /// <summary>
        /// 交通工具
        /// </summary>
        public Conveyance? Conveyance { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        public string Wechat { get; set; }
        /// <summary>
        /// 推荐人
        /// </summary>
        public string Reference { get; set; }
        /// <summary>
        /// 授权码
        /// </summary>
        public string InviteCode { get; set; }
        /// <summary>
        /// 业余爱好
        /// </summary>
        public List<Hobby> HobbyList { get; set; }
        /// <summary>
        /// 第三方卡号
        /// </summary>
        public string ThirdCardNo { get; set; }
        /// <summary>
        /// 是否接受邮递
        /// </summary>
        public bool IsPostal { get; set; }
        /// <summary>
        /// 关注信息
        /// </summary>
        public List<FocusInfo> FocusInfoList { get; set; }
        /// <summary>
        /// 接收信息方式
        /// </summary>
        public List<AcceptInfoType> AcceptInfoTypeList { get; set; }
        /// <summary>
        /// 购物喜好
        /// </summary>
        public List<ShoppingInterest> ShoppingInterestList { get; set; }
        /// <summary>
        /// 活动喜好
        /// </summary>
        public List<ActiveInterest> ActiveInterestList { get; set; }
        /// <summary>
        ///车牌号
        /// </summary>
        public string CarNO { get; set; }
        /// <summary>
        /// 证件类型
        /// </summary>
        public CredentialsType CredentialsType { get; set; }
        /// <summary>
        /// 证件号
        /// </summary>
        public string Credentials { get; set; }
        /// <summary>
        /// 子女生日1
        /// </summary>
        public DateTime? ChildrenBirthday1 { get; set; }
        /// <summary>
        /// 子女生日2
        /// </summary>
        public DateTime? ChildrenBirthday2 { get; set; }
        /// <summary>
        /// 子女生日3
        /// </summary>
        public DateTime? ChildrenBirthday3 { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        public object Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        public object Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public object Remark3 { get; set; }
        /// <summary>
        /// 备用字段4
        /// </summary>
        public object Remark4 { get; set; }
        /// <summary>
        /// 备用字段5
        /// </summary>
        public object Remark5 { get; set; }
        /// <summary>
        /// 备用字段6
        /// </summary>
        public object Remark6 { get; set; }
        /// <summary>
        /// 备用字段7
        /// </summary>
        public object Remark7 { get; set; }
        /// <summary>
        /// 备用字段8
        /// </summary>
        public object Remark8 { get; set; }
        /// <summary>
        /// 备用字段9
        /// </summary>
        public object Remark9 { get; set; }
        /// <summary>
        /// 备用字段10
        /// </summary>
        public object Remark10 { get; set; }
        /// <summary>
        /// 备用字段11
        /// </summary>
        public object Remark11 { get; set; }
        /// <summary>
        /// 备用字段12
        /// </summary>
        public object Remark12 { get; set; }
        /// <summary>
        /// 备用字段13
        /// </summary>
        public object Remark13 { get; set; }
        /// <summary>
        /// 备用字段14
        /// </summary>
        public object Remark14 { get; set; }
        /// <summary>
        /// 备用字段15
        /// </summary>
        public object Remark15 { get; set; }
        /// <summary>
        /// 备用字段16
        /// </summary>
        public object Remark16 { get; set; }
        /// <summary>
        /// 备用字段17
        /// </summary>
        public object Remark17 { get; set; }
        /// <summary>
        /// 备用字段18
        /// </summary>
        public object Remark18 { get; set; }
        /// <summary>
        /// 备用字段19
        /// </summary>
        public object Remark19 { get; set; }
        /// <summary>
        /// 备用字段20
        /// </summary>
        public object Remark20 { get; set; }

        #endregion

        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 卡代码
        /// </summary>
        public string CardCode { get; set; }
        /// <summary>
        /// 微信AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }
        /// <summary>
        /// 会籍项目ID
        /// </summary>
        public long? HjProjectID { get; set; }
        /// <summary>
        /// 会籍项目ID
        /// </summary>
        public string HjProjectName { get; set; }
    }

    public class UserSimpleCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }

        /// <summary>
        ///注册时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
    }

    #region Get
    public class UserGetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号(标准版通过手机号方式查询暂不支持)
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// SNSType
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 是否只查询用户
        /// </summary>
        public bool IsQueryOnlyUser { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }


    public class UserGetResponse : ResponseModel<UserCModel>
    {
    }

    public class UserGetSimpleResponse : ResponseModel<UserSimpleCModel>
    {
    }
    #endregion

    #region GetUserForOpen
    public class GetUserForOpenRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号(标准版通过手机号方式查询暂不支持)
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>

        public long UID { get; set; }
        /// <summary>
        /// 是否获取实时积分
        /// </summary>
        public bool ISRealBonus { get; set; }
        /// <summary>
        /// 绑定到的SNS平台
        /// </summary>
        public SNSType? MallCardSNStype { get; set; }
    }


    public class GetUserForOpenResponse : ResponseModel<UserCModelForOpen>
    {
    }

    #endregion


    #region Post

    public class UserPostCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 原始密码
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        ///新密码
        /// </summary>
        public string NewPwd { get; set; }
        #region 第三那方平台（微信、支付宝）用户使用字段
        /// <summary>
        /// 用户OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        #endregion

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }
        /// <summary>
        ///注册IP
        /// </summary>
        public string IP { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }

    public class UserPostCModelAuthCode
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 原始密码
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        ///新密码
        /// </summary>
        public string NewPwd { get; set; }
        #region 第三那方平台（微信、支付宝）用户使用字段
        /// <summary>
        /// 微信公众号OpenId授权码
        /// </summary>
        public string AuthCode { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        #endregion

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }
        /// <summary>
        ///注册IP
        /// </summary>
        public string IP { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }

    public class UserPostRequestV2 : RequestModel
    {
        /// <summary>
        /// 用户post数据
        /// </summary>
        public UserPostCModel UserPostCModel { get; set; }
        /// <summary>
        /// 用户字段信息
        /// </summary>
        public string UserInfo { get; set; }
        /// <summary>
        /// 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public int ModifySource { get; set; } = 0;
    }

    public class UserPostRequestAuthCode : RequestModel
    {
        /// <summary>
        /// 用户post数据
        /// </summary>
        public UserPostCModelAuthCode UserPostCModel { get; set; }
        /// <summary>
        /// 用户字段信息
        /// </summary>
        public string UserInfo { get; set; }
        /// <summary>
        /// 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public int ModifySource { get; set; } = 0;
    }

    public class UserPostResponse : ResponseModel<long>
    {

    }
    public class UserPostRequest : RequestModel
    {
        public UserCModel UserCModel { get; set; }
    }

    #endregion

    #region Change Pwd

    public class ChangeUserPwdRequest : RequestModel, ISearchKey
    {

        #region UserID修改
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 新密码
        /// </summary>
        public string Pwd { get; set; }
        #endregion

        #region 手机验证码修改

        /// <summary>
        /// 手机号码
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }
        /// <summary>
        /// 验证码类型
        /// </summary>
        public SMSType SMSType { get; set; }
        #endregion

        #region 使用旧密码修改

        /// <summary>
        /// 密码
        /// </summary>
        public string OldPwd { get; set; }

        #endregion

        /// <summary>
        /// 是否没有图形验证码
        /// </summary>
        public bool NotGraphicVCode { get; set; }

        #region 图形验证码
        /// <summary>
        /// 图形验 Keyword
        /// </summary>
        public string Keyword { get; set; }

        /// <summary>
        /// 登录、注册、完善手机等
        /// </summary>
        public MobileType Scene { get; set; }

        /// <summary>
        /// 类型，短信：1,图形：2
        /// </summary>
        public int GraphicType { get; set; }

        /// <summary>
        /// 图形验证码
        /// </summary>
        public string GraphicVCode { get; set; }
        #endregion

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }

    public class ChangeUserPwdResponse : ResponseModel
    {

    }

    #endregion

    #region HasVerMobile
    public class GetMallCardStatusRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 用户OauthID（openID）
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class GetMallCardStatusResponse : ResponseModel<bool>
    {

    }


    public class MemberStateCModel
    {
        /// <summary>
        /// 会员卡状态
        /// </summary>
        public bool IsMember { get; set; }
        /// <summary>
        /// 是否曾经存在联名会员卡
        /// </summary>
        public bool OnceExistISVMember { get; set; }
        /// <summary>
        /// 联名会员卡状态是否正常
        /// </summary>
        public bool IsISVMemberNormal { get; set; }
    }

    public class GetMallCardStatusResponseV2 : ResponseModel<MemberStateCModel>
    {
        public GetMallCardStatusResponseV2()
        {
        }
    }

    #endregion

    #region UserMerge
    public class UserMergeModel
    {
        public bool MergeUserHasMallCard { get; set; }
        public UserMergeModel()
        {
            MergeUserHasMallCard = true;
        }
    }
    public class UserMergeRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        /// <summary>
        /// 合并到的手机号账户
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 被合并的用户oauthid
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 被合并的用户ID
        /// </summary>
        public long MergeFromUID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }
    public class UserMergeResponse : ResponseModel<UserMergeModel>
    {
    }
    #endregion

    #region UserBindMobile
    public class UserBindMobileRequest : RequestModel
    {
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        #region 第三方平台用户ID
        /// <summary>
        /// OauthID(OpenID)
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        #endregion
    }
    #endregion

    #region ChangeUserMobile
    public class ChangeUserMobileRequest : RequestModel
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
    #endregion

    #region ChangeMobileWithoutNotification

    public class ChangeMobileWithoutNotificationRequest : RequestModel
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    #endregion

    #region ChangeUserMobileCheck

    public class ChangeUserMobileCheckRequest : RequestModel
    {
        /// <summary>
        /// 新手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

    }
    #endregion

    #region GetMemberState
    public class GetMemberStateRequest : RequestModel
    {
        public long MallID { get; set; }
        /// <summary>
        /// 微信用户
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 轻应用用户注册ID
        /// </summary>
        public string Token { get; set; }
    }
    public class GetMemberStateResponse : ResponseModel<SyncState>
    {
        public GetMemberStateResponse()
        {
            Data = SyncState.Processing;
        }
    }

    #endregion

    #region GetNoticeFavoriteAndCheckinCount
    public class NoticeFavoriteAndCheckinCountCModel
    {

        /// <summary>
        /// 未读消息数
        /// </summary>
        public long UnReadNoticeCount { get; set; }
        /// <summary>
        /// 关注品牌数
        /// </summary>
        public long BrandFavoriteCount { get; set; }
        /// <summary>
        /// 签到次数
        /// </summary>
        public long checkinCount { get; set; }
        /// <summary>
        /// 今日是否签到
        /// </summary>
        public bool IsCheckInToday { get; set; }
        /// <summary>
        /// 是否开启签到
        /// </summary>
        public bool IsOpenCheckin { get; set; }

        /// <summary>
        /// 签到奖励规则类型
        /// </summary>
        public CheckinRewardRuleType CheckinRewardRuleType { get; set; }
    }
    public class GetNoticeFavoriteAndCheckinCountRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// UserID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }

    public class GetNoticeFavoriteAndCheckinCountResponse : ResponseModel<NoticeFavoriteAndCheckinCountCModel>
    {
    }

    #endregion

    #region BonusHistoryUserList
    public class BonusHistoryCModel
    {
        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction? BonusAction { get; set; }
        /// <summary>
        /// 积分类型
        /// </summary>
        public string BonusType { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime? BonusTime { get; set; }
        /// <summary>
        /// 备注描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 积分历史记录ID
        /// </summary>
        public string BonusHistoryID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }


        /// <summary>
        /// 订单单号
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }


        public List<ConsumeSkuCModel> ConsumeSkuList { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
    }

    public class ConsumeSkuCModel
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuNumber { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        /// 商品单价
        /// </summary>
        public double ShopUnitCost { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double ShopNumber { get; set; }
        /// <summary>
        /// 总价（原价）
        /// </summary>
        public double ShopTotalPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountsAmount { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public double DealWithAmount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }
    public class BonusHistoryCModelRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        public DateTime? BonusStartTime { get; set; }
        public DateTime? BonusEndTime { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
    }

    public class BonusHistoryWhereReq : RequestModel
    {
        public long Id { get; set; }
        public long UserID { get; set; }

    }

    public class BonusHistoryCModelResponse : ResponseModel<List<BonusHistoryCModel>>
    {

    }

    public class BonusHistoryDetallsRes : ResponseModel<BonusHistoryCModel>
    {


    }


    public class BonusHistoryCModelV2
    {
        /// <summary>
        /// 积分变更历史
        /// </summary>
        public List<BonusHistoryCModel> BonusHistoryList { get; set; }
        /// <summary>
        /// 积分总额
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 商家电话
        /// </summary>
        public string TelPhone { get; set; }
        /// <summary>
        /// 剩余活动积分
        /// </summary>
        public double? ActiveBonus { get; set; }
    }
    public class BonusHistoryCModelResponseV2 : ResponseModel<BonusHistoryCModelV2>
    {

    }
    #endregion

    #region GetAuthStatusByOauthID

    public class GetAuthStatusByOauthIDRequest : RequestModel
    {

        public long MallID { get; set; }
        //
        // 摘要:
        //     用户OauthID（openID）
        public string OauthID { get; set; }
        public long UserID { get; set; }
        public SNSType SNSType { get; set; }
        public GetAuthStatusByOauthIDRequest()
        {
            SNSType = SNSType.WeiXin;
        }
    }

    public class GetAuthStatusByOauthIDResponse : ResponseModel<AuthStatus>
    {
    }
    #endregion

    #region LoginOut
    /// <summary>
    /// LoginOutRequest
    /// </summary>
    public class LoginOutRequest : RequestModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 微信openid
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 微信小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方平台类型
        /// </summary>
        public SNSType SNSType { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public LoginOutRequest()
        {
            SNSType = SNSType.WeiXin;
        }
    }
    #endregion

    #region LoginOff
    /// <summary>
    /// UserLoginOffRequest
    /// </summary>
    public class LoginOffRequest : RequestModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 微信openid
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 微信小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 0：注销，1:删除，
        /// </summary>
        public int LoginOffType { get; set; }
        /// <summary>
        /// 用户注销方式
        /// </summary>
        public UserLoginOffWays UserLoginOffWays { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Operator { get; set; }
    }
    #endregion

    #region GetUserBatch
    public class UserBatchCModel
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 支付宝用户ID
        /// </summary>
        public string AliPayUID { get; set; }
        /// <summary>
        /// 微信OauthID
        /// </summary>
        public string WXOauthID { get; set; }
        /// <summary>
        /// 新美大UID
        /// </summary>
        public string MeiTuanUID { get; set; }
        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 企业微信OauthID
        /// </summary>
        public string EnterpriseWeChatOauthID { get; set; }

    }

    public class UserBatchDicCModel
    {
        public Dictionary<string, UserBatchCModel> UserBatchDic { get; set; }
    }
    public class GetUserBatchModel
    {
        /// <summary>
        /// 参数类型 1：用户ID，2：手机号，3：会员卡号，4：会员ID，5：ApliUID，6：WXOpenID，7：MiniOpenID,8:yunshanfu,9:微信会员,10:抖音, 11-美团,12-大众点评
        /// </summary>
        public int ParaType { get; set; }
        /// <summary>
        /// 参数值
        /// </summary>
        public string ParaValue { get; set; }
        /// <summary>
        /// 参数唯一识别码
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    public class GetUserBatchRequest : RequestModel
    {
        public List<GetUserBatchModel> GetList { get; set; }
    }
    public class GetUserBatchResponse : ResponseModel<UserBatchDicCModel>
    {

    }

    #endregion

    #region GetUserByCarNo
    public class UserExpandCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
    public class GetUserExpandRequst : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo { get; set; }
    }
    public class GetUserExpandResponse : ResponseModel<UserExpandCModel>
    {

    }
    #endregion

    #region CreateMallCardForOpen
    public class CreateMallCardForOpenRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 卡等级
        /// </summary>
        public long? MemberCardConfigID { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }
        /// <summary>
        /// 会员信息字段
        /// </summary>
        public string UserInfo { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
    }
    public class CreateMallCardForOpenResponse : ResponseModel<long>
    {

    }
    #endregion

    #region ReCreateMallcard
    public class ReCreateMallcardRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 会员信息字段
        /// </summary>
        public string UserInfo { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    #endregion

    #region 消息中心，支付中心使用
    public class GetBatchPagingUserCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

    }
    /// <summary>
    /// 批量获取用户信息Response
    /// </summary>
    public class GetBatchUserResponse : ResponseModel<List<GetBatchPagingUserCModel>>
    {

    }

    /// <summary>
    /// 批量获取用户信息Request
    /// </summary>
    public class GetBatchUserRequest : RequestModel
    {
        /// <summary>
        /// 商场ID集合
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 用户ID集合
        /// </summary>
        public List<long> UserIDList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }
    }

    /// <summary>
    /// 批量获取用户信息Request(分页)
    /// </summary>
    public class GetBatchPagingUserRequest : RequestModel
    {
        /// <summary>
        /// 集团ID
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 商场ID集合
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 用户ID集合
        /// </summary>
        public List<long> UserIDList { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }
        /// <summary>
        /// 分页用户ID
        /// </summary>
        public long PagingUserID { get; set; }
        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    /// <summary>
    /// 批量获取用户ID Response
    /// </summary>
    public class GetBatchUserIDResponse : ResponseModel<List<long>>
    {

    }

    /// <summary>
    /// 批量获取用户ID Request
    /// </summary>
    public class GetBatchUserIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID集合
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 用户ID集合
        /// </summary>
        public List<long> UserIDList { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public int Sex { get; set; }
        /// <summary>
        /// 生日开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 生日结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 最小年龄
        /// </summary>
        public int? MinAge { get; set; }
        /// <summary>
        /// 最大年龄
        /// </summary>
        public int? MaxAge { get; set; }
    }

    /// <summary>
    /// 用户资料实体（支付中心，消息中心）
    /// </summary>
    public class UserInfoModel
    {
        public long UID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 年龄
        /// </summary> 
        public int? Age { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class GetBatchUserInfoResposne : ResponseModel<List<UserInfoModel>>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class GetBatchUserInfoRequest : RequestModel
    {
        /// <summary>
        /// 用户ID集合
        /// </summary>
        public List<long> UserIDList { get; set; }
    }
    #endregion
    #region AddMemberTag
    public class AddMemberTagRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 标签集合
        /// </summary>
        public List<long> MemberTagIDList { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

    }
    /// <summary>
    /// 删除会员标签
    /// </summary>
    public class DeleteMemberTagRequest : AddMemberTagRequest
    {
    }
    #endregion

    #region GetMemberTag
    public class MemberTagCModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 标签名称
        /// </summary>
        public string TagName { get; set; }

        /// <summary>
        /// 标签描述
        /// </summary>
        public string Content { get; set; }
    }

    public class UserMemberTagCModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 标签集合
        /// </summary>
        public List<MemberTagCModel> MemberTagList { get; set; }
    }

    public class GetMemberTagByUserIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
    }
    /// <summary>
    /// 根据UserID获取会员标签Response
    /// </summary>
    public class GetMemberTagByUserIDResponse : ResponseModel<UserMemberTagCModel>
    {

    }
    /// <summary>
    /// 获取会员标签Response(商场)
    /// </summary>
    public class GetMemberTagListResponse : ResponseModel<List<MemberTagCModel>>
    {

    }
    /// <summary>
    /// 获取会员标签Request(商场)
    /// </summary>
    public class GetMemberTagListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    #endregion

    /// <summary>
    /// 获取用户信息Request(分页)
    /// </summary>
    public class GetUserListByInvitedUIDRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 邀请人用户ID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// 创建开始时间
        /// </summary>
        public DateTime? CreateStartTime { get; set; }
        /// <summary>
        /// 创建结束时间
        /// </summary>
        public DateTime? CreateEndTime { get; set; }
        /// <summary>
        /// 分页用户ID
        /// </summary>
        public long PagingUserID { get; set; }
        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }

    public class GetUserListCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

    }
    /// <summary>
    /// 获取用户信息集合Response
    /// </summary>
    public class GetUserListByInvitedUIDResponse : ResponseModel<List<GetUserListCModel>>
    {

    }

    public class UserV2CModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(_Mobile) && _Mobile.StartsWith("Phone"))
                {
                    return "";
                }

                return _Mobile;
            }

            set { _Mobile = value; }
        }
        /// <summary>
        ///手机号
        /// </summary>
        private string _Mobile { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }

        /// <summary>
        ///注册时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 原始密码
        /// </summary>
        public string OldPwd { get; set; }
        /// <summary>
        ///新密码
        /// </summary>
        public string NewPwd { get; set; }
        /// <summary>
        /// 是否设置过密码
        /// </summary>
        public bool IsHasPwd { get; set; }

        #region 微信用户使用字段
        /// <summary>
        /// 用户OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        #endregion

        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }

        /// <summary>
        /// 用户资料
        /// </summary>
        public UserInfoV2CModel UserInfo { get; set; }
    }

    /// <summary>
    /// 用户资料V2实体
    /// </summary>
    public class UserInfoV2CModel
    {
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        public int? Age { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 身份证件号码
        /// </summary>
        public string IDNum { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        public Education? Education { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        public Marital? Marital { get; set; }
        /// <summary>
        /// 是否有子女
        /// </summary>
        public HasChildren? HasChildren { get; set; }

        /// <summary>
        /// 子女个数
        /// </summary>
        public int? ChildrenCount { get; set; }

        /// <summary>
        /// 省市区域{"ProvinceID":1,"CityID":2,"DistrictsID":3,"Province":"省","City":"市","Districts":"区"}
        /// </summary>
        public object ProvincialAreas { get; set; }
        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string Business { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        public Income? Income { get; set; }
        /// <summary>
        /// 交通工具
        /// </summary>
        public Conveyance? Conveyance { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        public string Wechat { get; set; }
        /// <summary>
        /// 推荐人
        /// </summary>
        public string Reference { get; set; }
        /// <summary>
        /// 邀请码
        /// </summary>
        public string InviteCode { get; set; }
        /// <summary>
        /// 业务爱好
        /// </summary>
        public List<Hobby> HobbyList { get; set; }
        /// <summary>
        /// 第三方卡号
        /// </summary>
        public string ThirdCardNo { get; set; }

        /// <summary>
        /// 是否接受邮递
        /// </summary>
        public bool? IsPostal { get; set; }
        /// <summary>
        /// 关注信息
        /// </summary>
        public List<FocusInfo> FocusInfoList { get; set; }
        /// <summary>
        /// 接收信息方式
        /// </summary>
        public List<AcceptInfoType> AcceptInfoTypeList { get; set; }
        /// <summary>
        /// 购物喜好
        /// </summary>
        public List<ShoppingInterest> ShoppingInterestList { get; set; }
        /// <summary>
        /// 活动喜好
        /// </summary>
        public List<ActiveInterest> ActiveInterestList { get; set; }
        /// <summary>
        ///车牌号
        /// </summary>
        public string CarNO { get; set; }
        /// <summary>
        /// 证件类型
        /// </summary>
        public CredentialsType CredentialsType { get; set; }
        /// <summary>
        /// 证件号
        /// </summary>
        public string Credentials { get; set; }
        /// <summary>
        /// 子女生日1
        /// </summary>
        public DateTime? ChildrenBirthday1 { get; set; }
        /// <summary>
        /// 子女生日2
        /// </summary>
        public DateTime? ChildrenBirthday2 { get; set; }
        /// <summary>
        /// 子女生日3
        /// </summary>
        public DateTime? ChildrenBirthday3 { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 备用字段4
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 备用字段5
        /// </summary>
        public string Remark5 { get; set; }
        /// <summary>
        /// 备用字段6
        /// </summary>
        public string Remark6 { get; set; }
        /// <summary>
        /// 备用字段7
        /// </summary>
        public string Remark7 { get; set; }
        /// <summary>
        /// 备用字段8
        /// </summary>
        public string Remark8 { get; set; }
        /// <summary>
        /// 备用字段9
        /// </summary>
        public string Remark9 { get; set; }
        /// <summary>
        /// 备用字段10
        /// </summary>
        public string Remark10 { get; set; }
        /// <summary>
        /// 备用字段11
        /// </summary>
        public string Remark11 { get; set; }
        /// <summary>
        /// 备用字段12
        /// </summary>
        public string Remark12 { get; set; }
        /// <summary>
        /// 备用字段13
        /// </summary>
        public string Remark13 { get; set; }
        /// <summary>
        /// 备用字段14
        /// </summary>
        public string Remark14 { get; set; }
        /// <summary>
        /// 备用字段15
        /// </summary>
        public string Remark15 { get; set; }
        /// <summary>
        /// 备用字段16
        /// </summary>
        public string Remark16 { get; set; }
        /// <summary>
        /// 备用字段17
        /// </summary>
        public string Remark17 { get; set; }
        /// <summary>
        /// 备用字段18
        /// </summary>
        public string Remark18 { get; set; }
        /// <summary>
        /// 备用字段19
        /// </summary>
        public string Remark19 { get; set; }
        /// <summary>
        /// 备用字段20
        /// </summary>
        public string Remark20 { get; set; }
    }

    #region GetUserV2
    public class GetUserV2Request : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// SNSType
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 是否查询用户资料
        /// </summary>
        public bool IsQueryUserInfo { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }


    public class GetUserV2Response : ResponseModel<UserV2CModel>
    {
    }
    #endregion

    #region GetFreezedUser
    public class GetFreezedUserRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 是否查询用户资料
        /// </summary>
        public bool IsQueryUserInfo { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID);
        }
    }


    public class GetFreezedUserResponse : ResponseModel<UserV2CModel>
    {
    }
    #endregion

    #region BindUserAndUserSNSInfo
    public class BindUserAndUserSNSInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// OpenID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// appID
        /// </summary>
        public string APPID { get; set; }
        /// <summary>
        /// SNS网站类别
        /// </summary>
        public SNSType SNSType { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID);
        }
    }
    #endregion

    #region UserChangeStatus
    public class UserChangeStatusRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 冻结/解冻用户
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 操作人ID
        /// </summary>
        public long UpdateID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
    }
    #endregion


    #region Get
    public class UserGetByUnionIDRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UnionID
        /// </summary>
        public string UnionID { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0},unionid:{1}", MallID.ToString(), UnionID);
        }
    }

    #endregion


    #region Get By MiniOpenId
    public class UserGetByMiniOpenIDRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// MiniOpenID
        /// </summary>
        public string MiniOpenID { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0},miniopenid:{1}", MallID.ToString(), MiniOpenID);
        }
    }

    #endregion

    public class GetUserRiskCenterDisposeConfigRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 场景：1|登陆（短信验证码） 2|登陆（一键授权）
        /// </summary>
        public int Scene { get; set; }


        public string GetSearchKey()
        {
            return string.Format("mid:{0},scene:{1}", MallID.ToString(), Scene);
        }
    }

    public class GetUserRiskCenterDisposeConfigResponse : ResponseModel<DisposeConfigItem>
    {
    }
    public class DisposeConfigItem
    {
        /// <summary>
        /// 场景：1|登陆（短信验证码） 2| 快捷登陆，即登陆（一键授权）
        /// </summary>
        public int Scene { get; set; }

        /// <summary>
        /// 是否启用
        /// </summary>
        public bool IsEnable { get; set; }

        /// <summary>
        /// 启用开始时间
        /// </summary>
        public DateTime? EnableStartTime { get; set; }

        /// <summary>
        /// 启用结束时间
        /// </summary>
        public DateTime? EnableEndTime { get; set; }

        /// <summary>
        /// 分级处置方式
        /// </summary>
        public List<UserRiskCenterDisposeConfigItem> DispositionRules { get; set; }

        /// <summary>
        /// 资损金额
        /// </summary>
        public decimal? LossAmount { get; set; }
    }
}
