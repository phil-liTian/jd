using Mc.Custom.Entity.Lease;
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
    /// 地锁升降记录
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class FloorLockLiftRecord : LIDEntity
    {

        #region 港汇地锁 新增 字段
        /// <summary>
        /// 项目商场APPID
        /// </summary>
        public string AppID;
        /// <summary>
        /// 记录编号
        /// </summary>
        public string RecordNo;
        /// <summary>
        /// IP 地址
        /// </summary>
        public string IPAddress;


        #region 2023/5/8,增加会员信息
        /// <summary>
        /// 会员卡号 
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 离场时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DepartureTime { get; set; }

        /// <summary>
        /// 降锁时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? DropLockTime { get; set; }
        /// <summary>
        /// 停车时长
        /// </summary>
        public string ParkingTime { get; set; }

        #endregion

        /// <summary>
        /// 操作日志
        /// </summary>
        public List<FloorLockRecordLog> Logs { get; set; }
        #endregion


        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID;

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile;

        /// <summary>
        /// 车牌号
        /// </summary>
        public string CarNo;

        /// <summary>
        /// 地锁名称
        /// </summary>
        public string LockName;

        /// <summary>
        /// 地锁标识 
        /// </summary>
        public string LockMac;

        /// <summary>
        /// 记录状态 1：降锁成功 2:降锁失败
        /// 新增：3：已完成(2022.10.18)
        /// </summary>
        public int State;

        /// <summary>
        /// 失败信息
        /// </summary>
        public string Message;

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public virtual DateTime CreateTime { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public FloorLockLiftRecord()
        {
            CreateTime = DateTime.Now;
        }
    }

    /// <summary>
    /// 地锁记录日志
    /// </summary>
    public class FloorLockRecordLog
    {
        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作内容
        /// </summary>
        public string Operation { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }
    }

}
