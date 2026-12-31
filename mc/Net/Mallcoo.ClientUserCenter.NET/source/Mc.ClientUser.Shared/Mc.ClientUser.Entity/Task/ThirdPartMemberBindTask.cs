using Mc.ClientUser.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Entity.Task
{
    /// <summary>
    /// 第三方会员绑定(绑定或解绑)任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ThirdPartMemberBindTask : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID(当前用户ID)
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 旧用户ID(解绑用户ID)
        /// </summary>
        public long OldUserID { get; set; }
        /// <summary>
        /// 用户授权token
        /// </summary>
        public string AuthToken { get; set; }
        /// <summary>
        /// 第三方平台用户ID
        /// </summary>
        public string OpenID { get; set; }
        /// <summary>
        /// 第三方平台用户ID-(删除会员卡操作时需要，不可以删除这个OpenID关联的卡)
        /// </summary>
        public string NotDelOpenID { get; set; }
        /// <summary>
        /// 平台类型
        /// </summary>
        public SNSType SNSType { get; set; }
        /// <summary>
        /// 任务状态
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
        /// 开始执行时间
        /// </summary>
        public DateTime? StartTime { get; set; }
        /// <summary>
        ///任务锁定状态（0：未锁定，1：锁定）
        /// </summary>
        public int LockSate { get; set; }
        /// <summary>
        /// 是否要执行删卡
        /// </summary>
        public bool IsDelCard { get; set; }
        /// <summary>
        /// 删卡OpenID（云闪付删卡需要用到旧的OpenID）
        /// </summary>
        public string DelOpenID { get; set; }
        /// <summary>
        /// 删卡任务状态
        /// </summary>
        public SyncState DelCardState { get; set; }
        /// <summary>
        ///删卡异常信息
        /// </summary>
        public string DelCardErrorMessage { get; set; }
        /// <summary>
        /// 是否要执行开卡
        /// </summary>
        public bool IsOpenCard { get; set; }
        /// <summary>
        ///开卡任务状态
        /// </summary>
        public SyncState OpenCardState { get; set; }
        /// <summary>
        ///开卡异常信息
        /// </summary>
        public string OpenCardErrorMessage { get; set; }
        #region 基础字段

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
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ThirdPartMemberBindTask()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            SyncState = Mc.ClientUser.Enum.SyncState.Processing;
            Status = Status.Normal;
            LockSate = 0;
            DelCardState= Mc.ClientUser.Enum.SyncState.Processing;
            OpenCardState= Mc.ClientUser.Enum.SyncState.Processing;
        }
    }
}
