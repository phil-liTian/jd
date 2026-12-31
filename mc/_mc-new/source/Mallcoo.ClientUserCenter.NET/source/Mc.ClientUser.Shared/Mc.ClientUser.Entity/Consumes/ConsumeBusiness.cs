using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.ClientUser.Entity.Consumes
{
    /// <summary>
    /// 消费业务关联表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ConsumeBusiness : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 消费ID
        /// </summary>
        public long ConsumeID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 参与业务类型(1:消费积分)
        /// </summary>
        public int BusinessType { get; set; }
        /// <summary>
        /// 业务是否成功状态
        /// </summary>
        public bool BusinessStatus { get; set; }
        /// <summary>
        /// 异常信息
        /// </summary>
        public string ErrMessage { get; set; }
        /// <summary>
        /// 回调执行状态
        /// </summary>
        public bool CallBackStatus { get; set; }
        /// <summary>
        /// 回调异常信息
        /// </summary>
        public string CallBackErrMessage { get; set; }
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
        #endregion

        public ConsumeBusiness()
        {
            CreateTime = DateTime.Now;
        }
    }
}
