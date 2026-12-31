using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity
{
    [BsonIgnoreExtraElements]
    public class OffLineUserAndMallCard : IEntity<string>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }
        public long MallID { get; set; }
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
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 微信号
        /// </summary>
        public string Wechat { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        ///车牌号
        /// </summary>
        public string CarNO { get; set; }
        public string OpenID { get; set; }
        public string PWD { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 卡样代码
        /// </summary>
        public string CardLevel { get; set; }
        /// <summary>
        /// 卡ID
        /// </summary>
        public string CardId { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double? Bonus { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime? CreateTime { get; set; }
        /// <summary>
        /// 开卡时间
        /// </summary>
        public DateTime? ApplyTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 证件类型
        /// </summary>
        public CredentialsType CredentialsType { get; set; }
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
        /// 用户昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 开卡来源商场ID
        /// </summary>
        public long SourceMallID { get; set; }
    }
}
