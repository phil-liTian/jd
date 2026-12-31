using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using Mc.Mall.Enum;

namespace Mc.Mall.PPEntity
{
    [Serializable]
    [BsonIgnoreExtraElements]

    public class User_PP : IAutoIncr<long>
    {
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        ///姓名
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        ///头像
        /// </summary>
        public string Avatar { get; set; }

        /// <summary>
        ///身份证号
        /// </summary>
        public string IDNum { get; set; }

        /// <summary>
        ///性别 
        /// </summary>
        public GenderType Gender { get; set; }

        /// <summary>
        ///手机（登录账号）
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string UMobile { get; set; }

        /// <summary>
        ///密码
        /// </summary>
        public string Pwd { get; set; }

        /// <summary>
        /// 用户密码
        /// </summary>
        public List<UserPwd> UserPwd { get; set; }

        /// <summary>
        /// 用户车牌号列表
        /// </summary>
        public List<string> PlateNoList { get; set; }

        /// <summary>
        /// 猫酷账号
        /// </summary>
        public long MallcooNo { get; set; }

        /// <summary>
        /// 猫酷币
        /// </summary>
        public double Coin { get; set; }

        /// <summary>
        ///积分
        /// </summary>
        public decimal Point { get; set; }
        /// <summary>
        /// 美食诚信积分
        /// </summary>
        public double IntegrityPoint { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 通讯地址
        /// </summary>
        public string Adress { get; set; }

        /// <summary>
        ///注册时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///数据来源
        /// </summary>
        public DataSource Source { get; set; }

        /// <summary>
        ///最后登录时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastLoginTime { get; set; }

        /// <summary>
        ///最后登录城市
        /// </summary>
        public string LastLoginCity { get; set; }

        /// <summary>
        ///最后登录的ip
        /// </summary>
        public string IP { get; set; }

        /// <summary>
        /// token
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// 登录次数
        /// </summary>
        public long LoginCount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 手机机器码
        /// </summary>
        public string IMEI { get; set; }
        /// <summary>
        /// 手机UUID
        /// </summary>
        public string UUID { get; set; }

        /// <summary>
        /// 应用类型
        /// </summary>
        public int AppType { get; set; }

        /// <summary>
        /// 用户类型
        /// </summary>
        public UserType UserType { get; set; }

        /// <summary>
        /// 创建时间的微秒(用于统计)
        /// </summary>
        public long MillisecondsTime { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long? MallID { get; set; }

        /// <summary>
        /// 是否验证手机号
        /// </summary>
        public bool IsCheckMobile { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 项目类型（标准版商场专用 2016.2.3）
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        /// 是否万象城回迁数据
        /// </summary>
        public bool IsWxcImport { get; set; }



    }
    /// <summary>
    /// 用户密码
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class UserPwd
    {
        /// <summary>
        ///密码
        /// </summary>
        public string Pwd;

        /// <summary>
        /// 项目类型
        /// </summary>
        public int Type;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime;

        /// <summary>
        /// 项目账号(王府井)
        /// </summary>
        public string Account;

        /// <summary>
        /// DES密码(王府井)
        /// </summary>
        public string DesPwd;

        /// <summary>
        ///手机号
        /// </summary>
        public string Mobile;

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName;

        /// <summary>
        /// 头像
        /// </summary>
        public string Avatar;

        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource DataSource;

        /// <summary>
        /// 
        /// </summary>
        public UserPwd()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;

            Account = "";
            DesPwd = "";
        }
    }
}
