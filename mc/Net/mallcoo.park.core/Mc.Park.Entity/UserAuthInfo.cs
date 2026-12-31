using Mc.Park.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Entity
{
    /// <summary>
    /// 用户授权信息（权益使用）
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserAuthInfo : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        ///// <summary>
        ///// 车场ID
        ///// </summary>
        //public long ParkID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 允许使用的抵扣类型（适用于线下环境）
        /// </summary>
        public List<DeductionType> AllowDeductionTypes { get; set; }

        /// <summary>
        /// 允许使用的抵扣编号
        /// </summary>
        public List<string> AllowOrderRecord { get; set; }

        /// <summary>
        /// 绑定时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public UserAuthInfo()
        {
            AllowDeductionTypes = new List<DeductionType>();
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="uid"></param>
        /// <param name="allowDeductionTypes"></param>
        public UserAuthInfo(long mallID, long uid, List<DeductionType> allowDeductionTypes)
        {
            MallID = mallID;
            UID = uid;
            AllowDeductionTypes = allowDeductionTypes;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
