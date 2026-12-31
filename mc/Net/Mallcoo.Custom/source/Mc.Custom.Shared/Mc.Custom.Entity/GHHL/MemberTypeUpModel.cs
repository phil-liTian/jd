using Mc.Custom.Enum.GHHL;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.GHHL
{
    /// <summary>
    /// 会员卡等级升级
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MemberTypeUpModel : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID;

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName;

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile;

        /// <summary>
        /// 会员卡卡号
        /// </summary>
        public string CardNo;

        /// <summary>
        /// 小票图片地址
        /// </summary>
        public string[] PosTicketPhoto;

        /// <summary>
        /// 上传时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态，0：待审核，1：已审核，-1：驳回
        /// </summary>
        public MemberTypeUpStatus Status;

        /// <summary>
        /// 审核时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ApprovedTime;

        /// <summary>
        /// 审核人ID
        /// </summary>
        public long ApproverID;

        /// <summary>
        /// 审核人
        /// </summary>
        public string Approver;

        /// <summary>
        /// 未通过审核原因
        /// </summary>
        public string UnApprovedReason;

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark;

        /// <summary>
        /// 构造函数
        /// </summary>
        public MemberTypeUpModel()
        {
            Status = MemberTypeUpStatus.WaitApprove;
            CreateTime = DateTime.Now;
        }
    }
}
