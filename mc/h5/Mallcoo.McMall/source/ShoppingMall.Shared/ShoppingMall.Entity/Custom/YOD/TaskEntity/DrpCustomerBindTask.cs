using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.YOD.TaskEntity
{
    /// <summary>
    /// 分销用户关系绑定任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DrpCustomerBindTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 分享人UiD
        /// </summary>
        public long SharerUID { get; set; }

        /// <summary>
        /// C端用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 执行次数
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 执行时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ExecuteTime { get; set; }

        /// <summary>
        /// 执行状态 
        /// </summary>
        public ExecuteStatusEnum ExecuteStatus { get; set; }

        /// <summary>
        /// 是否查找关系绑定上级
        /// </summary>
        public bool BindParent { get; set; }


        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

        public DrpCustomerBindTask()
        {
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
        }

        public DrpCustomerBindTask(long mallID, long sharerUID, long uID,bool bindParent=false)
        {
            MallID = mallID;
            SharerUID = sharerUID;
            UID = uID;
            CreateTime = DateTime.Now;
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            ExecuteTime = DateTime.Now;
            BindParent = bindParent;
        }
    }
}
