using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.LaXin
{
    /// <summary>
    /// 员工拉新 分享领取奖励任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class StaffLaXinReceiveAwardTask : Repository.IEntity.IAutoIncr<long>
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
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 参与用户昵称
        /// </summary>
        public string NickName { get; set; }

        /// <summary>
        /// 参与用户手机号
        /// </summary>
        public string Mobile { get; set; }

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
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 任务执行描述
        /// </summary>
        public string Msg { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public StaffLaXinReceiveAwardTask()
        {
            ExecuteStatus = ExecuteStatusEnum.WaitExecute;
            CreateTime = DateTime.Now;
            ExecuteTime = DateTime.Now;
        }

        /// <summary>
        /// 构造
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uID"></param>
        /// <param name="nickName"></param>
        /// <param name="mobile"></param>
        public StaffLaXinReceiveAwardTask(long mallID, long uID, string nickName, string mobile)
            :this()
        {
            MallID = mallID;
            UID = uID;
            NickName = nickName;
            Mobile = mobile;
        }
    }
}
