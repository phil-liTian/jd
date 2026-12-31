using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.BI
{
    /// <summary>
    /// BI接口配置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class BIRequestConfig : IAutoIncr<long>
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
        /// 项目ID
        /// </summary>
        public long ProjectId { get; set; }
        /// <summary>
        /// 接口地址 - 私有化bi支持
        /// </summary>
        public string APIUrl { get; set; }
        /// <summary>
        /// 私有化BI - 应用信息
        /// </summary>
        public SPLBIApp SPLBIApp { get; set; }
        /// <summary>
        /// 接口Action
        /// </summary>
        public string Action { get; set; }
        /// <summary>
        /// 接口类型
        /// </summary>
        public string APIType { get; set; }
        /// <summary>
        /// 接口ID
        /// </summary>
        public string APIID { get; set; }
        /// <summary>
        /// 接口Key
        /// </summary>
        public string APIKey { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string StartDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndDate { get; set; }
        /// <summary>
        /// 分组条件
        /// </summary>
        public List<BIRequestSelectGroupItemModel> SelectGroups { get; set; }
        /// <summary>
        /// 其他参数
        /// </summary>
        public string OtherData { get; set; }
        /// <summary>
        /// 字段映射字典
        /// </summary>
        public Dictionary<string, string> PropertiesMapperDic { get; set; }
        /// <summary>
        /// 额外请求头
        /// </summary>
        public Dictionary<string,string> RequestHeader { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
    }
    [BsonIgnoreExtraElements]
    public class BIRequestSelectGroupItemModel
    {
        public long? Category { get; set; }
        public string Code { get; set; }
        public string Type { get; set; }
        public string Value { get; set; }
        public IEnumerable<object> Values { get; set; }
    }
    /// <summary>
    /// 私有化BI应用
    /// </summary>
    [BsonIgnoreExtraElements]
    public class SPLBIApp
    {
        public string AppId { get; set; }
        public string Secret { get; set; }
        public string IV { get; set; }
        public string Version { get; set; }
    }
}
