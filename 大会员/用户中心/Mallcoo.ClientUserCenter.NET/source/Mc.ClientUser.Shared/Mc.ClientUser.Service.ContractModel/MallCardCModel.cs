using Mc.Mall.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Service.ContractModel
{
    /// <summary>
    /// 会员DTO
    /// </summary>
    public class MallCardCModel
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
        /// 商场id
        /// </summary>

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
        /// 会员卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 当前会员卡名称（等级）
        /// </summary>

        public string CardTitle { get; set; }
        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 缓存积分
        /// </summary>
        public double CacheBonus { get; set; }
        /// <summary>
        /// 积分(累计的)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>

        public string CardNo { get; set; }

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
        /// 条形码
        /// </summary>
        public string BarCode { get; set; }
        /// <summary>
        /// 动态码刷新时间
        /// </summary>
        public int RefreshTime { get; set; }
        /// <summary>
        /// 验证码
        /// </summary>
        public string VerificationCode { get; set; }
        /// <summary>
        /// 条形码二维码是否自定义0:不自定义，1：条形码二维码都自定义，2：只有条形码自定义，3：只有二维码自定义，目前只有0,1两种类型）
        /// </summary>
        public int IsCodeCustom { get; set; }
        /// <summary>
        /// 异步卡开失败状态码(7:超时，1成功，其他是失败)
        /// </summary>
        public int SyncErrCode { get; set; }
        /// <summary>
        /// 是否绑卡
        /// </summary>
        public bool IsBindCard { get; set; }
        /// <summary>
        /// 异步卡开失败状态码(7:超时，1成功，其他是失败)
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 异步开卡提示
        /// </summary>
        public string SyncMsg { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 卡代码
        /// </summary>
        public string CardCode { get; set; }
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
        [Obsolete("此字段废弃")]
        public string UserName { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        [Obsolete("此字段废弃")]
        public GenderType Gender { get; set; }
        /// <summary>
        /// 年龄
        /// </summary>
        [Obsolete("此字段废弃")]
        public int Age { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        [Obsolete("此字段废弃")]
        public DateTime? Birthday { get; set; }
        /// <summary>
        /// 身份证件号码
        /// </summary>
        [Obsolete("此字段废弃")]
        public string IDNum { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Email { get; set; }
        /// <summary>
        /// 学历
        /// </summary>
        [Obsolete("此字段废弃")]
        public Education? Education { get; set; }
        /// <summary>
        /// 婚姻状况
        /// </summary>
        [Obsolete("此字段废弃")]
        public Marital? Marital { get; set; }
        /// <summary>
        /// 是否有子女
        /// </summary>
        [Obsolete("此字段废弃")]
        public HasChildren? HasChildren { get; set; }
        /// <summary>
        /// 子女个数
        /// </summary>
        [Obsolete("此字段废弃")]
        public int ChildrenCount { get; set; }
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
        /// 详细地址
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Business { get; set; }
        /// <summary>
        /// 收入
        /// </summary>
        [Obsolete("此字段废弃")]
        public Income? Income { get; set; }
        /// <summary>
        /// 交通工具
        /// </summary>
        [Obsolete("此字段废弃")]
        public Conveyance? Conveyance { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Wechat { get; set; }
        /// <summary>
        /// 推荐人
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Reference { get; set; }
        /// <summary>
        /// 授权码
        /// </summary>
        [Obsolete("此字段废弃")]
        public string InviteCode { get; set; }
        /// <summary>
        /// 业余爱好
        /// </summary>
        [Obsolete("此字段废弃")]
        public List<Hobby> HobbyList { get; set; }
        /// <summary>
        /// 第三方卡号
        /// </summary>
        [Obsolete("此字段废弃")]
        public string ThirdCardNo { get; set; }
        /// <summary>
        /// 是否接受邮递
        /// </summary>
        [Obsolete("此字段废弃")]
        public bool IsPostal { get; set; }
        /// <summary>
        /// 关注信息
        /// </summary>
        [Obsolete("此字段废弃")]
        public List<FocusInfo> FocusInfoList { get; set; }
        /// <summary>
        /// 接收信息方式
        /// </summary>
        [Obsolete("此字段废弃")]
        public List<AcceptInfoType> AcceptInfoTypeList { get; set; }
        /// <summary>
        /// 购物喜好
        /// </summary>
        [Obsolete("此字段废弃")]
        public List<ShoppingInterest> ShoppingInterestList { get; set; }
        /// <summary>
        /// 活动喜好
        /// </summary>
        [Obsolete("此字段废弃")]
        public List<ActiveInterest> ActiveInterestList { get; set; }
        /// <summary>
        ///车牌号
        /// </summary>
        [Obsolete("此字段废弃")]
        public string CarNO { get; set; }
        /// <summary>
        /// 备用字段1
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Remark1 { get; set; }
        /// <summary>
        /// 备用字段2
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Remark2 { get; set; }
        /// <summary>
        /// 备用字段3
        /// </summary>
        [Obsolete("此字段废弃")]
        public string Remark3 { get; set; }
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
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 激活时间
        /// </summary>
        public DateTime BISyncTime { get; set; }
        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }

        /// <summary>
        /// 会籍项目ID
        /// </summary>
        public long? HjProjectID { get; set; }

        /// <summary>
        /// 会籍项目ID最后修改时间
        /// </summary>
        public DateTime? HjProjectTime { get; set; }

        public MallCardCModel()
        {
            Status = Status.Normal;
            SyncState = SyncState.Success;
        }
    }

    #region GET
    public class MallCardGetRequest : RequestModel, ISearchKey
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
        ///卡号
        /// </summary>
        public string CardNO { get; set; }
        /// <summary>
        /// 手机
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 是否获取实时积分
        /// </summary>
        public bool ISRealBonus { get; set; }
        /// <summary>
        /// 是否获取会员卡升降级信息
        /// </summary>
        public bool IsCardDegree { get; set; }
        /// <summary>
        /// 是否只返回第三方CRM数据
        /// </summary>
        public bool IsOnlyThirdCRM { get; set; }
        /// <summary>
        /// 是否返回动态二维码
        /// </summary>
        public bool IsDynamicCode { get; set; }
        /// <summary>
        /// 是否不同步会员信息
        /// </summary>
        public bool IsNotSyncMemberInfo { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},mobile:{1}", MallID.ToString(), Mobile);
        }
        public MallCardGetRequest()
        {
            IsDynamicCode = true;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class MallCardGetResponse : ResponseModel<MallCardCModel>
    {

    }
    #endregion

    #region Post

    public class MallCardPostCModel
    {
        #region 更新会员卡必填字段
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }
        #endregion

        #region 微信及支付宝开卡（完善用户信息）必填字段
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
        ///UnionID
        /// </summary>
        public string UnionID { get; set; }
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


        #region 用户字段
        /// <summary>
        /// 登录密码
        /// </summary>
        public string Pwd { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        #endregion

        /// <summary>
        ///轻UID
        /// </summary>
        public string LightUID { get; set; }

        /// <summary>
        /// 指定会员卡类型
        /// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        ///// 商场id
        ///// </summary>

        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>

        public long UID { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource;
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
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
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 构造函数
        /// </summary>
        public MallCardPostCModel()
        {
            DataSource = DataSource.Web;
        }
    }
    public class MallCardPostRequestV2 : RequestModel
    {
        /// <summary>
        ///开卡，选卡信息
        /// </summary>
        public MallCardPostCModel MallCardPostCModel { get; set; }

        /// <summary>
        /// 会员信息字段
        /// </summary>
        public string UserInfo { get; set; }
        /// <summary>
        /// 变更来源 0|未设置 1| 后台 2| 移动端 3| 接口
        /// </summary>
        public int ModifySource { get; set; } = 0;
    }
    public class MallCardPostRequest : RequestModel
    {
        public MallCardCModel MallCardCModel { get; set; }
    }
    #endregion

    #region UpdateMallCard
    public class UpdateMallCardRequest : RequestModel
    {
        #region 查询字段
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 第三方CRM关联ID
        /// </summary>
        public string RefID_get { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNO_get { get; set; }
        #endregion

        #region 关联字段
        /// <summary>
        /// 更新人ID
        /// </summary>
        public long UpdterID { get; set; }
        /// <summary>
        /// 更新人
        /// </summary>
        public string Updator { get; set; }
        #endregion

        #region 更新字段
        /// <summary>
        /// 第三方CRM关联ID:RefID,卡号:CardNO,积分:Bonus,第三方卡等级:VipGrade，mallcoo会员等级ID:MemberCardConfigID,Status:会员状态,Remark:修改状态备注，GraderecordRemark：修改等级备注
        /// </summary>
        public Dictionary<string, string> UpdateDic { get; set; }
        #endregion
        /// <summary>
        /// 变动备注
        /// </summary>
        public string Desc { get; set; }
    }

    #endregion

    #region MemberPrivilegeCModel
    /// <summary>
    /// 
    /// </summary>
    public class MemberPrivilegeCModel
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户当前所处的等级
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 特权模板
        /// </summary>
        public PrivilegeTemplate PrivilegeTemplate { get; set; }
        /// <summary>
        /// 特权列表
        /// </summary>
        public List<MemberPrivilegeItem> MemberPrivilegeItemList { get; set; }
    }
    /// <summary>
    ///特权详情
    /// </summary>
    public class MemberPrivilegeItem
    {
        /// <summary>
        /// 主标题
        /// </summary>
        public string MainTitle { get; set; }
        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 特权详情
        /// </summary>
        public string Detail { get; set; }
        /// <summary>
        /// 会员卡特权
        /// </summary>
        public List<CardTypePrivilege> CardTypePrivilegeList { get; set; }
    }
    /// <summary>
    /// 卡类型特权
    /// </summary>
    public class CardTypePrivilege
    {
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MemberCardConfigID { get; set; }
        /// <summary>
        /// 是否支持
        /// </summary>
       // public bool IsSupport { get; set; }
        /// <summary>
        /// 显示文字
        /// </summary>
        public string Display { get; set; }
    }

    /// <summary>
    /// 会员权益2.0
    /// </summary>
    public class MemberPrivilegeV2CModel
    {
        /// <summary>
        /// 用户当前所处的等级
        /// </summary>
        public long MemberCardConfigID { get; set; }

        /// <summary>
        /// 权益列表
        /// </summary>
       public List<MemberPrivilegeV2Item> MemberPrivilegeV2ItemList { get; set; }
    }
    public class MemberPrivilegeV2Item
    {
        /// <summary>
        ///自增主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 会员权益标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 会员权益副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 会员权益类型 1:自动发放类权益,2:参与资格类权益,3:展示类权益
        /// </summary>
        public PrivilegeType PrivilegeType { get; set; }

        /// <summary>
        /// 会员权益图标
        /// </summary>
        public string IconUrl { get; set; }

        /// <summary>
        /// 会员权益内容
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 自动发放类权益
        /// </summary>
        public AutoPrivilege AutoPrivilege { get; set; }

        /// <summary>
        /// 参与资格类权益
        /// </summary>
        public QualificationPrivilege QualificationPrivilege { get; set; }

        /// <summary>
        /// 展示类权益
        /// </summary>
        public OnlyShowPrivilege OnlyShowPrivilege { get; set; }
    }
    public class AutoPrivilege
    {
        public string ID { get; set; }
        public string Name { get; set; }
    }
    public class QualificationPrivilege
    {
        public string ID { get; set; }
        public string Name { get; set; }
    }
    public class OnlyShowPrivilege
    {
        public string LinkUrl { get; set; }
    }
    #endregion
    #region GetMemberPrivilege
    public class GetMemberPrivilegeRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UserID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class GetMemberPrivilegeResponse : ResponseModel<MemberPrivilegeCModel>
    {

    }
    public class GetMemberPrivilegeV2Request : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
        /// <summary>
        /// 当前选中的会员卡等级ID
        /// </summary>
        public long MemberCardConfigID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0}", MallID);
        }
    }
    public class GetMemberPrivilegeV2Response : ResponseModel<MemberPrivilegeV2CModel>
    {

    }
    public class GetMemberPrivilegeDetailV2Request
    {
        public long ID { get; set; }
        public long MallID { get; set; }
        public long UserID { get; set; }
    }
    public class GetMemberPrivilegeDetailV2Response : ResponseModel<MemberPrivilegeV2Item>
    {

    }
    public class GetMemberPrivilegeStyleRequest
    {
        public long MallID { get; set; }
    }
    public class GetMemberPrivilegeStyleResponse : ResponseModel<GetMemberPrivilegeStyle>
    {

    }
    public class GetMemberPrivilegeStyle
    {
        /// <summary>
        /// 风格类型
        /// </summary>
        public int StyleType { get; set; }

        /// <summary>
        /// 背景图片
        /// </summary>
        public string BgImageUrl { get; set; }

        /// <summary>
        /// 背景颜色
        /// </summary>
        public string BgColor { get; set; }
    }
    #endregion

    #region UnBindMallCard

    public class UnBindMallCardRequest : RequestModel
    {
        public long MallID { get; set; }
        public long UserID { get; set; }
    }

    #endregion

    #region
    public class CodeGetCModel
    {
        /// <summary>
        /// 二维码
        /// </summary>
        public string QrCode { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string BarCode { get; set; }
    }
    public class CodeGetRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
    }
    public class CodeGetResponse : ResponseModel<CodeGetCModel>
    { }

    public class ChangeMallCardStatusRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 关联ID（第三方卡ID）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 修改等级业务类型：1-传统升降级，2-成长值，3-MP后台，4-CRM后台，5-开放平台，6-接口，7-其他 8- One蛇口回调
        /// </summary>
        public int BusinessType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    #endregion

    #region UpdateOnlineMallCard
    public class UpdateOnlineMallCardRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 第三方CRM关联ID
        /// </summary>
        public string RefID_get { get; set; }
        /// <summary>
        /// 变更前等级
        /// </summary>
        public string BeforeGradeID { get; set; }
        /// <summary>
        /// 变更后等级
        /// </summary>
        public string AfterGradeID { get; set; }
        /// <summary>
        /// 升降级发生时间
        /// </summary>
        public DateTime GradeChangeTime { get; set; }
        /// <summary>
        /// 升降级类型
        /// </summary>
        public GradeType GradeType { get; set; }
        /// <summary>
        /// 变动备注
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 升降级规则ID
        /// </summary>
        public long? GradeChangeRuleID { get; set; }
        /// <summary>
        /// 升降级变更类型
        /// </summary>
        public GradeChangeType? GradeChangeType { get; set; }
    }
    #endregion

    #region GetBatchMallCard
    public class GetBatchMallCardCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>

        public long UID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>

        public long MallID { get; set; }
        //// <summary>
        ///// 会员卡类型ID
        ///// </summary>

        public long? CardTypeID { get; set; }
    }
    /// <summary>
    /// 批量MallCardResponse
    /// </summary>
    public class GetBatchMallCardResponse : ResponseModel<List<GetBatchMallCardCModel>>
    {

    }

    /// <summary>
    /// 批量MallCardRequest
    /// </summary>
    public class GetBatchMallCardRequest : RequestModel
    {
        /// <summary>
        /// 卡样集合
        /// </summary>
        public List<long> CardTypeIDList { get; set; }
        /// <summary>
        /// 用户ID集合
        /// </summary>
        public List<long> UserIDList { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 生日开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        /// 生日结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool? IsBindUser { get; set; }
    }

    /// <summary>
    /// 批量MallCardRequest
    /// </summary>
    public class GetBatchPagingMallCardRequest : RequestModel
    {
        /// <summary>
        /// 卡样集合
        /// </summary>
        public List<long> CardTypeIDList { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status? Status { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool? IsBindUser { get; set; }
        /// <summary>
        /// 条数
        /// </summary>
        public int PageSize { get; set; }
    }
    #endregion

    #region {GetDynamicMemberNo}
    public class GetDynamicMemberNoResponse : ResponseModel<string>
    {

    }

    public class GetDynamicMemberNoRequest : RequestModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }
    #endregion

    #region MallCardSNS
    /// <summary>
    /// 会员与第三方SNS平台关联Dto
    /// </summary>
    public class MallCardSNSCModel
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
        /// 关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
    }

    public class GetMallCardSNSRequest : RequestModel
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
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
    }

    public class GetMallCardSNSResponse : ResponseModel<MallCardSNSCModel>
    {

    }
    #endregion

    #region GetMallCardByDynamicMmeberNo
    public class GetMallCardByDynamicNoRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 动态会员码
        /// </summary>
        public string DynamicMemberNo { get; set; }
    }
    public class GetMallCardByDynamicNoResponse : ResponseModel<MallCardCModel>
    {

    }
    #endregion

    #region 异步开卡相关接口
    /// <summary>
    /// 异步开会员卡
    /// </summary>
    public class AsyncOpenCardCModel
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
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        ///提示信息
        /// </summary>
        public string SyncMessage { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
    }

    public class GetAsyncOpenCardRequest : RequestModel, ISearchKey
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
        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1},mobile:{2}", MallID.ToString(), UserID.ToString(), Mobile);
        }
    }
    public class GetAsyncOpenCardResponse : ResponseModel<AsyncOpenCardCModel>
    {

    }
    #endregion

    public class ChangeOnlineUserMobileRequest : RequestModel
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
        ///线下CRM会员关联ID
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 旧手机号
        /// </summary>
        public string OldMobile { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }
    #region 注销会员
    public class LoginOffMallCardRequest : RequestModel
    {
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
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

    #region { 根据手机号获取对应商场的用户ID }

    /// <summary>
    /// 根据手机号获取对应商场的用户ID
    /// </summary>
    public class GetMallCardUserIDRequest : RequestModel
    {
        /// <summary>
        /// 参数校验
        /// </summary>
        /// <returns>true：校验不通过，false：校验通过</returns>
        public bool IsInvalid() => string.IsNullOrWhiteSpace(Mobile) || !MallIds.Any();
        
        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 商场ID列表
        /// </summary>
        public List<long> MallIds { get; set; } = new List<long>();
    }

    /// <summary>
    /// 商场ID对应的用户ID
    /// </summary>
    public class GetMallCardUserIDCModel
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
    }

    public class GetMallCardUserIDResponse : ResponseModel<List<GetMallCardUserIDCModel>>
    {

    }
    
    #endregion

    #region { 开放平台获取会员信息（加密手机号或者临时授权码） }

    public class MallCardGetForOpenRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 开放平台开发者AppID
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 临时授权码
        /// </summary>
        public string Ticket { get; set; }

        /// <summary>
        /// 加密手机号
        /// </summary>
        public string EncryptedMobile { get; set; }
        
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{EncryptedMobile},ticket:{Ticket}";
        }
    }
    
    /// <summary>
    /// 
    /// </summary>
    public class MallCardGetForOpenResponse : ResponseModel<MallCardForOpenModel>
    {

    }

    /// <summary>
    /// 会员DTO（交投开放平台定制）
    /// </summary>
    public class MallCardForOpenModel
    {
        /// <summary>
        /// 主键
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        /// 会员卡等级
        /// </summary>
        public CardLevel CardLevel { get; set; }

        /// <summary>
        /// 当前会员卡名称（等级）
        /// </summary>
        public string CardTitle { get; set; }
        
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 手机号（加密手机号）
        /// </summary>
        public string EncryptedMobile { get; set; }
        
        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }
        
        /// <summary>
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        
        /// <summary>
        /// 用户头像
        /// </summary>
        public string Avatar { get; set; }
        
        /// <summary>
        /// 微信小程序OpenId
        /// </summary>
        public string WxMiniOpenId { get; set; }
    }

    #endregion

    #region GET 会员信息（成都IFS定制）
    public class MallCardGetInfoRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID（指定查询，优先于四选一入参）
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 手机号（与会员卡号、微信公众号OpenID、OpenUserID四选一，四选一内第一优先级，查不到不做其它入参补充查询）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 会员卡号（与手机号、微信公众号OpenID、OpenUserID四选一）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 微信公众号OpenID（与手机号、会员卡号、OpenUserID四选一）
        /// </summary>
        public string WXOpenID { get; set; }
        /// <summary>
        /// 开放平台唯一ID（与手机号、会员卡号、微信公众号OpenID四选一，暂不支持，待开放平台提供数据源）
        /// </summary>
        public string OpenUserID { get; set; }

        public string GetSearchKey()
        {
            return string.Format("mid:{0},uid:{1},mobile:{2}", MallID.ToString(), UserID.ToString(), Mobile);
        }
    }

    /// <summary>
    /// 会员信息（成都IFS定制）
    /// </summary>
    public class MallCardGetInfoCModel
    {
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }
        /// <summary>
        /// 会员卡名称（等级）
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 性别（0未知 1男 2女）
        /// </summary>
        public int Gender { get; set; }
        /// <summary>
        /// 开放平台唯一ID。入参带了则原样回传；否则按商场和用户向开放平台补查，查不到为空
        /// </summary>
        public string OpenUserID { get; set; }
        /// <summary>
        /// 手机号（原样返回，不拆国际区号；云CRM脱敏号返回空）
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 国际电话区号。非中国大陆手机号才有值，大陆号为空
        /// </summary>
        public string InternationalMobileCode { get; set; }
        /// <summary>
        /// 微信公众号OpenID
        /// </summary>
        public string WXOpenID { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 资料是否完善（固定字段清单全部有值：卡号、等级、姓名、手机号、性别、证件类型、证件号码、出生日期、省、市、区）
        /// </summary>
        public bool IsProfileComplete { get; set; }
    }

    public class MallCardGetInfoResponse : ResponseModel<MallCardGetInfoCModel>
    {

    }
    #endregion
}
