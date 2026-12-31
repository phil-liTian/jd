
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;

namespace Mc.Mall.PPEntity
{
    /// <summary>
    /// 商场会员
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MallCard_PP : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 卡号 （会员卡卡号）
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 卡号id (会员编号)
        /// </summary>
        public string CardID { get; set; }

        /// <summary>
        /// 用户UID[为0表示未绑定猫酷用户]  
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 卡等级
        /// </summary>
        public string CardGrade { get; set; }

        /// <summary>
        /// 性别
        /// </summary>
        public GenderType Gender { get; set; }

        /// <summary>
        ///状态
        /// </summary>
        public Status Status { get; set; }



        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 积分(累计的)
        /// </summary>
        public double TotalBonus { get; set; }

        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 会员卡类型
        /// </summary>
        public string CardType { get; set; }

        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 证件号码
        /// </summary>
        public string IDCard { get; set; }


        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime ApplyTime { get; set; }

        /// <summary>
        /// 生日
        /// </summary>
        public DateTime? Birthday { get; set; }

        /// <summary>
        /// 居住地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public DataSource? DataSource { get; set; }
        /// <summary>
        /// 会员级别
        /// </summary>
        public string VipGrade { get; set; }


        /// <summary>
        /// 构造函数
        /// </summary>
        public MallCard_PP()
        {
            Gender = GenderType.Female;
            Status = Status.Normal;
            Bonus = TotalBonus = 0;

        }

    }
}
