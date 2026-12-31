using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using MongoDB.FrameworkSerializer;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 用户
    /// </summary>
    [BsonIgnoreExtraElements]
    //此处使继承IEntity 不继承自增，因为项目发布时会产生微信短时间内多次回调，生成多个 usersnsinfo 和 user
    public class User : IEntity<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>    
        /// 平台版本 1：标准版，项目版
        /// </summary>
        public int PlatForm { get; set; }

        /// <summary>
        /// 用户Token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar { get; set; }
        /// <summary>
        /// 真实姓名
        /// </summary>
        //public string Name { get; set; }
        /// <summary>
        /// 生日
        /// </summary>
        //[BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        //public DateTime? Birthday { get; set; }

        /// <summary>
        /// 通讯地址
        /// </summary>
        //public string Address { get; set; }
        /// <summary>
        /// Gender
        /// </summary>
        //public GenderType Gender { get; set; }
        /// <summary>
        /// 证件号
        /// </summary>
        //public string IDNum { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }
        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }
        /// <summary>
        ///密码
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        [Encryption]
        [BsonElement("Mobile_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<User, string>))]
        public string Mobile { get; set; }
        /// <summary>
        ///最后登录的ip
        /// </summary>
        public string IP { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 更新时间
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
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///最后登录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        /// 手机认证状态
        /// </summary>
        public MobileVerStatus MobileVerStatus { get; set; }
        /// <summary>
        /// 登录次数
        /// </summary>
        public long LoginCount { get; set; }
        /// <summary>
        /// 项目版来源UID
        /// </summary>
        public long PPUID { get; set; }
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }

        /// <summary>
        /// 设备来源
        /// </summary>
        public DataSource? DataSource { get; set; }
        /// <summary>
        /// 业务来源ID{开放平台：1}
        /// </summary>
        public int BusinessSourceID { get; set; }
        /// <summary>
        /// 业务来源自定义数据
        /// </summary>
        public string BusinessSourceData { get; set; }
        /// <summary>
        /// BI同步数据时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime BISyncTime { get; set; }
        /// <summary>
        /// 是否是用户自行注销
        /// </summary>
        public bool IsUserLoginOff { get; set; }
        /// <summary>
        /// 注销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LoginOffTime { get; set; }
        /// <summary>
        /// 是否注销(2021-11-8 与会员表统一使用)
        /// </summary>
        public bool IsLoginOff { get; set; }
        /// <summary>
        /// LogicID
        /// </summary>
        public long? LogicID { get; set; }

        public User()
        {
            PlatForm = 1;
            Status = Status.Normal;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            BISyncTime = DateTime.Now;

            //必须给加密字段初始化默认值
            Mobile = "";
        }
    }
}
