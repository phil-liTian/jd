using Mc.Custom.Enum.Survey;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.Survey
{
    /// <summary>
    /// 组合问卷
    /// </summary>
   public  class SurveyGroupActivity:LBaseMPEntity
    {
        /// <summary>
        /// 组合名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 问卷活动ID
        /// </summary>
        public List<long> ActivityIds { get; set; }
        /// <summary>
        /// 活动
        /// </summary>
        [BsonIgnore]
        public List<ActivityInfo> Activities{ get; set; }
    }
    /// <summary>
    /// 活动详情
    /// </summary>
    public class ActivityInfo {
        /// <summary>
        /// ID
        /// </summary>
        public long  Id { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public SurveyStatus Status { get; set; }
    }
}
