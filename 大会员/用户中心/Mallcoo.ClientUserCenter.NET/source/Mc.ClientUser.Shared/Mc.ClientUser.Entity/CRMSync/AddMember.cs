#if Mc_ClientUser_Entity
using Mc.Mall.Enum;
#else
using Mallcoo.Lib.Enum;
#endif
using Mc.ClientUser.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.CRMSync
{
    /// <summary>
    /// 开卡任务表，索引字段 MalID,UID
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AddMember : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 会员卡ID
        /// </summary>
        public long MallCardID { get; set; }

        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否换卡
        /// </summary>
        public bool IsChangeCard { get; set; }
        /// <summary>
        /// 微信小程序openid
        /// </summary>
        public string MiniOpenID { get; set; }
        /// <summary>
        /// 微信OpenID
        /// </summary>
        public string OauthID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 开卡用户授权token
        /// </summary>
        public string Access_Token { get; set; }
        /// <summary>
        /// 会员卡类型
        /// </summary>
        public long? CardTypeID { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 登录密码
        /// </summary>
        public string Pwd { get; set; }


        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 异步卡开失败状态码(7:超时，1成功，其他是失败)
        /// </summary>
        public int SyncErrCode { get; set; }
        /// <summary>
        /// 异步开卡状态
        /// </summary>
        public SyncState SyncState { get; set; }
        /// <summary>
        /// 同步次数
        /// </summary>
        public int SyncTimes { get; set; }
        /// <summary>
        ///提示信息
        /// </summary>
        public string SyncMessage { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource;
        /// <summary>
        /// 开始执行时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        ///任务锁定状态（0：未锁定，1：锁定）
        /// </summary>
        public int LockSate { get; set; }
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// 开卡操作人ID（后台开卡自 UpdatorID）
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 开卡操作人（后台开卡自 Updator）
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        ///UnionID
        /// </summary>
        public string UnionID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public bool isLocalCrmMQ { get; set; }

        #region 用户会员信息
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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
        public string ProvincialAreas { get; set; }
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ChildrenBirthday1 { get; set; }
        /// <summary>
        /// 子女生日2
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ChildrenBirthday2 { get; set; }
        /// <summary>
        /// 子女生日3
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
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

        public AddMember()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            SyncState = Mc.ClientUser.Enum.SyncState.Processing;
            Status = Status.Normal;
            LockSate = 0;
        }
    }
}
