using Mc.Custom.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity
{
    /// <summary>
    /// 商场选择的定制模块
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MallCustomModule : IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public List<MallModule> MallModuleList { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }
    }

    public class MallModule
    {
        /// <summary>
        /// ID
        /// </summary>
        public long ID { get; set; }

        public string Name { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 图标
        /// </summary>
        public string Icon { get; set; }

        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 是否保持URL原始大小写（true：按原样保存；false：自动转为小写，向后兼容默认行为）
        /// </summary>
        public bool KeepUrlOriginalCase { get; set; }

        /// <summary>
        /// 描述说明
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 子功能点
        /// </summary>
        public List<ModuleFunc> FuncList { get; set; }
    }

    public class ModuleFunc
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public string Desc { get; set; }
    }
}
