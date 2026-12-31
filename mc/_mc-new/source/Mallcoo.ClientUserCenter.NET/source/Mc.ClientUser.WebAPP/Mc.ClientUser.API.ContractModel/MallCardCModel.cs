using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    /// <summary>
    /// 会员基本信息
    /// </summary>
    public class MallCardCModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }

        #region 选卡必填字段
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        #endregion

        /// <summary>
        /// 异步开卡状态（0、不存在；1、处理中；2、成功；3、失败）
        /// </summary>
        public int SyncState { get; set; }

        /// <summary>
        /// 异步卡开失败状态码(7:超时，1成功，其他是失败)
        /// </summary>
        public int SyncErrCode { get; set; }

        /// <summary>
        /// 异步开卡提示
        /// </summary>
        public string SyncMsg { get; set; }

        /// <summary>
        /// 会员id
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 卡图片
        /// </summary>
        public string CardPhoto { get; set; }

        /// <summary>
        /// 用户UID
        /// </summary>
        public long? UID { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public int? Gender { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// ProjectType
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 是否需要选卡
        /// </summary>
        public bool IsNeedChooseCard { get; set; }

        /// <summary>
        /// 二维码
        /// </summary>
        public string QrCode { get; set; }

        /// <summary>
        /// 条形码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 升级后会员卡名称
        /// </summary>

        public string CardTitleUP { get; set; }
        /// <summary>
        /// 升级所需积分
        /// </summary>

        public double UpdateBonus { get; set; }

        /// <summary>
        /// 会员卡升级起始积分
        /// </summary>
        public double CardDegreedeBonus { get; set; }

        /// <summary>
        /// 积分(累计的)
        /// </summary>

        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public double? Bonus { get; set; }

        /// <summary>
        /// 会员卡使用说明
        /// </summary>
        public string CardUseDesc { get; set; }
        /// <summary>
        /// 是否支持会员卡解除绑定
        /// </summary>
        public bool IsUnbindMallCard { get; set; }
        /// <summary>
        /// 是否支持关联实体卡
        /// </summary>
        public bool IsBindMallCard { get; set; }
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        /// <summary>
        /// 重新开卡时，是否不需要填写会员开卡字段
        /// </summary>
        public bool IsNotFillFieldForReCreateMallCard { get; set; }
    }


    /// <summary>
    /// 会员DTO
    /// </summary>

    public class MallCardCModelV2
    {

        #region 更新会员卡必填字段
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        #endregion

        #region 微信开卡（完善用户信息）必填字段
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OauthID { get; set; }
        #endregion

        #region 选卡必填字段
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        #endregion

        /// <summary>
        ///// 商场id
        ///// </summary>

        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>

        public long UID { get; set; }

        #region 会员卡基础数据
        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>

        public long? CardTypeID { get; set; }

        /// <summary>
        /// 当前会员卡名称（等级）
        /// </summary>

        public string CardTitle { get; set; }
        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>

        public double Bonus { get; set; }

        /// <summary>
        /// 积分(累计的)
        /// </summary>

        public double TotalBonus { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>

        public string CardNo { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>

        public string Mobile { get; set; }


        /// <summary>
        /// 使用积分是否需要密码
        /// </summary>

        public bool IsNeedPwd { get; set; }
        /// <summary>
        /// 卡图片
        /// </summary>
        public string CardPhoto { get; set; }
        /// <summary>
        /// 会员卡二维码
        /// </summary>
        public string QrCode { get; set; }
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
        #endregion

        #region 会员卡升级相关数据
        /// <summary>
        /// 升级后会员卡名称
        /// </summary>

        public string CardTitleUP { get; set; }
        /// <summary>
        /// 升级所需积分
        /// </summary>

        public double UpdateBonus { get; set; }

        /// <summary>
        /// 会员卡升级起始积分
        /// </summary>
        public double CardDegreedeBonus { get; set; }
        #endregion

        /// <summary>
        /// 状态
        /// </summary> 

        public Status Status { get; set; }



        #region 用户会员信息字段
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
        ///// <summary>
        ///// 省ID
        ///// </summary>
        //public long ProvinceID { get; set; }
        ///// <summary>
        ///// 省
        ///// </summary>
        //public string Province { get; set; }
        ///// <summary>
        ///// 市ID
        ///// </summary>
        //public long CityID { get; set; }
        ///// <summary>
        ///// 市
        ///// </summary>
        //public string City { get; set; }
        ///// <summary>
        /////区ID
        ///// </summary>
        //public long DistrictsID { get; set; }
        ///// <summary>
        ///// 区
        ///// </summary>
        //public string Districts { get; set; }
        /// <summary>
        /// 省市区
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
        //public List<Hobby> HobbyList { get; set; }
        public string HobbyList { get; set; }
        /// <summary>
        /// 第三方卡号
        /// </summary>
        public string ThirdCardNo { get; set; }
        /// <summary>
        /// 是否接受邮递
        /// </summary>
        public string IsPostal { get; set; }
        /// <summary>
        /// 关注信息
        /// </summary>
        //public List<FocusInfo> FocusInfoList { get; set; }
        public string FocusInfoList { get; set; }
        /// <summary>
        /// 接收信息方式
        /// </summary>
        //public List<AcceptInfoType> AcceptInfoTypeList { get; set; }
        public string AcceptInfoTypeList { get; set; }
        /// <summary>
        /// 购物喜好
        /// </summary>
        //public List<ShoppingInterest> ShoppingInterestList { get; set; }
        public string ShoppingInterestList { get; set; }
        /// <summary>
        /// 活动喜好
        /// </summary>
        //public List<ActiveInterest> ActiveInterestList { get; set; }
        public string ActiveInterestList { get; set; }
        /// <summary>
        ///车牌号
        /// </summary>
        public string CarNO { get; set; }
        /// <summary>
        /// 证件类型
        /// </summary>
        public CredentialsType? CredentialsType { get; set; }
        /// <summary>
        /// 证件号
        /// </summary>
        public string Credentials { get; set; }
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
        /// 备用字段3
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark5 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark6 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark7 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark8 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark9 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark10 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark11 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark12 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark13 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark14 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark15 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark16 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark17 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark18 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark19 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        public string Remark20 { get; set; }
        #endregion

        /// <summary>
        /// 用户登录密码
        /// </summary>
        public string Pwd { get; set; }


        #region 会员卡配置数据
        /// <summary>
        /// 是否开启会员卡自动升级
        /// </summary>
        public bool IsCardAutoUpgrade { get; set; }

        #endregion
    }


    #region Get
    public class MallCardGetRequest : RequestModel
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
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 验证码
        /// </summary>
        public string VCode { get; set; }
    }

    public class MallCardGetResponse : ResponseModel<MallCardCModel>
    {

    }
    #endregion

    #region Post
    public class MallCardPostRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// UserID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 是否需要密码
        /// </summary>
        public bool IsHavePwd { get; set; }

        /// <summary>
        /// 密码
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        /// 手机账号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 短信验证码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// mcSetting
        /// </summary>
        public string mcSetting { get; set; }

        /// <summary>
        /// MallCardID
        /// </summary>
        public long MallCardID { get; set; }

        #region 微信/支付宝开卡（完善用户信息）必填字段
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OauthID { get; set; }

        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 微信小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 开卡用户授权token
        /// </summary>
        public string Access_Token { get; set; }
        /// <summary>
        /// AppID
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 小程序AppID
        /// </summary>
        public string MiniAppID { get; set; }
        #endregion

        #region 选卡必填字段
        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否换卡
        /// </summary>
        public bool IsChangeCard { get; set; }
        #endregion

        #region 业务来源
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        #endregion

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource { get; set; }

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

        /// <summary>
        /// 邀请人ID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// UnionID
        /// </summary>
        public string UnionID { get; set; }

        /// <summary>
        /// 是否有绑卡字段
        /// </summary>
        public bool HaveBindCardFieldsList { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
    }
    public class MallCardPostResponse : ResponseModel<MallCardCModel>
    {

    }
    #endregion

    #region UnBindMallCard

    public class UnBindMallCardRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UserID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1}", MallID.ToString(), UserID.ToString());
        }
    }

    #endregion

}
