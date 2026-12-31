using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.CustomPage
{
    /// <summary>
    /// 定制配置页面
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class CustomPageConfig : LBaseMPEntity
    {
        /// <summary>
        /// 页面名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 页面标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 组件清单
        /// </summary>
        public List<CustomPageControlItemModel> Controls { get; set; }
    }

    /// <summary>
    /// 单个组件信息
    /// </summary>
    public class CustomPageControlItemModel
    {
        /// <summary>
        /// 数据的JsonKey
        /// </summary>
        public string JsonKey { get; set; }
        /// <summary>
        /// 组件名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 表单name
        /// </summary>
        [BsonIgnore]
        public string InputName { get; set; }
        [BsonIgnore]
        public string GetValueJs { get; set; }
        /// <summary>
        /// 组件ID
        /// </summary>
        public long ControlId { get; set; }
        /// <summary>
        /// 是否为必填项
        /// </summary>
        public bool IsRequired { get; set; }
        /// <summary>
        /// 是否为基础组件
        /// </summary>
        public bool IsBasicControl { get; set; }
    }
}
