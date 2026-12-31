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
    /// 优惠规则设置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DiscountRuleSetting : IAutoIncr<string>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        
        /// <summary>
        /// 类型
        /// </summary>
        public int BusiType { get; set; }

        /// <summary>
        /// 分类ID ，比如，车场存ParkID，影院存CinemaID，团购存TuanID
        /// </summary>
        public string BusiID { get; set; }

        /// <summary>
        /// 互斥组
        /// </summary>
        public List<MutexModel> MutexList { get; set; }

        /// <summary>
        /// 上限组
        /// </summary>
        public List<UpperLimitModel> UpperList { get; set; }

        public long UpdateID { get; set; }

        public string UpdateUserName { get; set; }

        public DateTime UpdateTime { get; set; }
    }

    /// <summary>
    /// 互斥项
    /// </summary>
    public class MutexModel
    {
        public List<string> OrderRecordList { get; set; }
    }

    /// <summary>
    /// 上限项
    /// </summary>
    public class UpperLimitModel
    {
        public List<string> OrderRecordList { get; set; }
        public int UpperAmount { get; set; }
    }
}
