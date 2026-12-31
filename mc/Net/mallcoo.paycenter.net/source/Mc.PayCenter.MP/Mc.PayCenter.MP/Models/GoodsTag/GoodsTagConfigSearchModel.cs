using Mc.PayCenter.Entity;
using MongoDB.Bson.Serialization.Attributes;
using static Google.Protobuf.WellKnownTypes.Field.Types;

namespace Mc.PayCenter.MP.Models
{
    public class GoodsTagConfigSearchModel
    {
        /// <summary>
        /// GoodsTag
        /// </summary>
        public string GoodsTag { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EndTime { get; set; }
    }
}
