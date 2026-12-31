using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.PPEntity
{
    [Serializable]
    [BsonIgnoreExtraElements]
    public class AppSetting : IEntity<string>
    {
        #region 项目版标准版区分字段
        /// <summary>
        /// 产品版本（1：标准版；2项目版）
        /// </summary>
        public int Product_Ver;

        #endregion
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }
        /// <summary>
        /// 唯一标示ID 与ProjectType值相等
        /// </summary>
        [BsonElement("ID")]
        public int ProjectType;
        /// <summary>
        /// 关联商场/商家ID列表
        /// </summary>
        public List<long> IDList;
        /// <summary>
        /// App配置信息 构造函数
        /// </summary>
        public AppSetting()
        {
            IDList = new List<long>();
            Product_Ver = 2;//项目版
        }
    }
}
