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
#if NETSTANDARD || NET462
using MongoDB.FrameworkSerializer;
#endif

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 商场会员卡
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCard : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 项目类型
        /// </summary>
        public long ProjectType { get; set; }

        /// <summary>
        ///// 商场id
        ///// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]
        /// </summary>
        public long UID { get; set; }
        #region 会员卡基础
        ///// <summary>
        ///// 会员卡类型ID
        ///// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }
        /// <summary>
        /// 会员卡等级 [0~10 数字越大等级越高]
        /// </summary>
        [Obsolete("字段已废弃")]
        public CardLevel CardLevel { get; set; }
        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 缓存积分
        /// </summary>
        public double CacheBonus { get; set; }

        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分(累计的,该字段废弃)
        /// </summary>
        public double TotalBonus { get; set; }
        /// <summary>
        /// 消费总额
        /// </summary>
        public double TotalConsume { get; set; }

        /// <summary>
        /// 开卡时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 手机号
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("Mobile_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<MallCard, string>))]
#endif
        public string Mobile { get; set; }

        /// <summary>
        /// 外部关联编号（当系统对接第三方系统时，创建用户成功对方返回第三方系统的编号。当系统对接猫酷的CRM，外部编号=会员卡号）
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 是否来自第三方
        /// </summary>
        public bool IsFromThird { get; set; }
        /// <summary>
        /// 是否绑卡
        /// </summary>
        public bool IsBindCard { get; set; }
        /// <summary>
        /// 手机认证状态(词字段在2.0 版本中以迁至user表中，2.0发布后该字段废弃删除)
        /// </summary>
        public AuthStatus AuthStatus { get; set; }
        /// <summary>
        /// 是否绑定到用户
        /// </summary>
        public bool IsBindUser { get; set; }
        /// <summary>
        /// 同步时间（第三方会员卡同步）
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime SyncTime { get; set; }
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
        #endregion

        #region 开卡字段
        /// <summary>
        /// 姓名
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("UserName_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<MallCard, string>))]
#endif
        public string UserName { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public GenderType? Gender { get; set; }
        /// <summary>
        /// 证件号码
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("IDNum_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<MallCard, string>))]
#endif
        public string IDNum { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 居住地址
        /// </summary>
#if NETSTANDARD || NET462
        [Encryption]
        [BsonElement("Address_enc")]
        [BsonSerializer(typeof(FrameworkStringSerializer<MallCard, string>))]
#endif
        public string Address { get; set; }
        /// <summary>
        /// 职业
        /// </summary>
        public string Business { get; set; }
        /// <summary>
        /// 星云会员卡
        /// </summary>
        public string XingYUNCardNO { get; set; }
        #endregion

        #region 基础字段
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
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
        /// 状态
        /// </summary> 
        public Status Status { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }

        #endregion

        #region 集团商场
        /// <summary>
        /// 是否集团商场激活方式开卡
        /// </summary>
        public bool IsActive { get; set; }
        #endregion
        /// <summary>
        /// 邀请人UID
        /// </summary>
        public long InvitedUID { get; set; }
        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }
        /// <summary>
        /// 开卡来源商场名称
        /// </summary>
        public string SourceMallName { get; set; }
        /// <summary>
        /// 数据恢复字段
        /// </summary>
        public string ReSetDesc { get; set; }
        #region 会员注销相关
        /// <summary>
        /// 注销时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LoginOffTime { get; set; }
        /// <summary>
        /// 是否注销
        /// </summary>
        public bool IsLoginOff { get; set; }
        #endregion
        /// <summary>
        /// 会员解绑时间
        /// </summary>
        public DateTime UnBindTime { get; set; }
        /// <summary>
        /// LogicID
        /// </summary>
        public long? LogicID { get; set; }

        /// <summary>
        /// 会籍项目ID
        /// </summary>
        public long? HjProjectID { get; set; }

        /// <summary>
        /// 会籍项目ID最后修改时间
        /// </summary>
        public DateTime? HjProjectTime { get; set; }

        public MallCard()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            AuthStatus = AuthStatus.Authenticated;
            ApplyTime = DateTime.Now;
            SyncTime = DateTime.Now;
            DataSource = Mall.Enum.DataSource.Web;
            IsActive = false;
            BISyncTime = DateTime.Now;

            //必须给加密字段初始化默认值
            UserName = "";
            IDNum = "";
            Address = "";
            Mobile = "";
        }

    }
}
