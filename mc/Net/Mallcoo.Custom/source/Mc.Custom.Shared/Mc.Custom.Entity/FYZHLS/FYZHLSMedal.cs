using Mc.Custom.Enum.Common;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.FYZHLS
{
    /// <summary>
    /// 复豫智慧零售 根据标签配置勋章
    /// </summary>
    [BsonIgnoreExtraElements]
    public class FYZHLSMedal : LBaseMPEntity
    { 
        /// <summary>
        /// 自定义标签，BI获取
        /// </summary>
        public MedalTag Tag { get; set; }
        //public string Title { get; set; }
        /// <summary>
        /// 高亮图
        /// </summary>
        public string BrightImageUrl { get; set; }
        /// <summary>
        /// 灰度图
        /// </summary>
        public string GreyImageUrl { get; set; }
        /// <summary>
        /// 详情
        /// </summary>
        public string Content { get; set; }
        public  int Rank { get; set; }
        public Status Status { get; set; }

    }
    public class MedalTag
    {
        public string ID { get; set; }

        public string Name { get; set; }

        public int TypeID { get; set; }
    }
}
