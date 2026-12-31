using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.ClientUser.Enum;

namespace Mc.ClientUser.Entity
{
    /// <summary>
    /// 会员注销记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MemberLoginOffHistory : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 项目ID
        /// </summary>
        public long ProjectType { get; set; }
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
        /// 开卡时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ApplyTime { get; set; }
        /// <summary>
        /// 昵称
        /// </summary>
        public string NickName { get; set; }
        /// <summary>
        /// 注销方式
        /// </summary>
        public UserLoginOffWays LoginOffWays { get; set; }
        /// <summary>
        /// 积分(当前拥有的)
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remarks { get; set; }
        /// <summary>
        /// 会员ID
        /// </summary>
        public long MallCardID { get; set; }
        /// <summary>
        /// 会员卡上外部ID
        /// </summary>
        public string MallCardRefID { get; set; }
        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string MallCardNo { get; set; }
      
        /// <summary>
        /// 会员卡类型ID
        /// </summary>
        public long? CardTypeID { get; set; }

        /// <summary>
        /// 会员卡名称
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 是否已推送事件
        /// </summary>
        public bool IsPubMQ { get; set; }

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
        ///最后一次修改时间  , string remarks="", long creatorID = 0, string creator = ""
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary> 
        public Status Status { get; set; }

        #endregion
        /// <summary>
        /// 构造函数
        /// </summary>
        public MemberLoginOffHistory()
        {
            Status = Status.Normal;
            UpdateTime = DateTime.Now;
            CreateTime = DateTime.Now;
            IsPubMQ = false;
        }
    }
}
