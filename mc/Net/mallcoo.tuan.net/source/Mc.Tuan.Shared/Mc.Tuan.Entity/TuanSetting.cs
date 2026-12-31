using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class TuanSetting : IEntity<int>
    {
        /// <summary>
        /// 只使用ID为1的那条数据
        /// </summary>
        [BsonId]
        public int ID { get; set; }
        /// <summary>
        /// 使用支付中心
        /// </summary>
        public bool UsePayCenter { get; set; }
        /// <summary>
        /// 使用老支付流程的商场
        /// </summary>
        public List<long> UseOldPayMalls { get; set; }
    }
}
