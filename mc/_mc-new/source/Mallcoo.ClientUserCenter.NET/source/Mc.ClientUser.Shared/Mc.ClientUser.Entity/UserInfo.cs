using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
#if NETSTANDARD || NET462
using MongoDB.FrameworkSerializer;
#endif
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 用户资料，索引字段 UID
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserInfo : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 项目类型(集团ID)
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        ///// 首次开卡商场ID
        ///// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 姓名
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("UserName_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<UserInfo, string>))]
#endif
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
        /// 出生年份
        /// </summary>
        public int? BirthorYear { get; set; }
        /// <summary>
        /// 身份证件号码
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("IDNum_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<UserInfo, string>))]
#endif
        public string IDNum { get; set; }
        /// <summary>
        /// 邮箱
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("Email_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<UserInfo, string>))]
#endif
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
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("ProvincialAreas_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<UserInfo, string>))]
#endif
        public string ProvincialAreas { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("Address_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<UserInfo, string>))]
#endif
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
        
        /// <summary>
        /// 会员标签ID
        /// </summary>
        public List<long> MemberTagIDList { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态 
        /// </summary>
        public Status Status { get; set; }
        public UserInfo()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Status.Normal;

            //必须给加密字段初始化默认值
            UserName = "";
            IDNum = "";
            Address = "";
            ProvincialAreas = "";
            Email = "";
        }
    }
}
