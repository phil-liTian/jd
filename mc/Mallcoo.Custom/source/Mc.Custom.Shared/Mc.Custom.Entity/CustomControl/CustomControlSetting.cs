using Mc.Custom.Enum.CustomControl;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CustomControl
{
    /// <summary>
    /// 定制插件设置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomControlSetting : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        public long MallID { get; set; }
        public List<CustomControlModel> Items { get; set; }
    }

    public class CustomControlModel
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public ControlDataSourceEnum DataSource { get; set; }
        /// <summary>
        /// 展示方式
        /// </summary>
        public ShowTypeEnum ShowType { get; set; }
        /// <summary>
        /// 显示数量
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public SortEnum Sort { get; set; }
    }
}
