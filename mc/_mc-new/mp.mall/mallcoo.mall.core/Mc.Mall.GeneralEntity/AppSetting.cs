using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.GeneralEntity
{
    #region App配置信息（项目版的表）
    /// <summary>
    /// APP配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class AppSetting : IEntity<string>
    {
        #region 项目版标准版区分字段
        /// <summary>
        /// 产品版本（1：标准版；2项目版）
        /// </summary>
        public int Product_Ver { get; set; }

        #endregion

        /// <summary>
        /// _id
        /// </summary>
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }

        /// <summary>
        /// 唯一标示ID 与ProjectType值相等
        /// </summary>
        [BsonElement("ID")]
        public int ProjectType { get; set; }

        /// <summary>
        /// 集团商场名称
        /// </summary>
        public string Name;

        /// <summary>
        /// 关联商场/商家ID列表
        /// </summary>
        public List<long> IDList { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public AppSetting()
        {
            IDList = new List<long>();
            Product_Ver = 2;//项目版
        }
    }
    #endregion
}
