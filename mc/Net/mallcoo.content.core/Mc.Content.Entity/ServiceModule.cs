using Mc.Content.Enum;
using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.Entity
{
    /// <summary>
    /// 服务
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ServiceModule : IAutoIncr<long>
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 标题   
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 标题图标
        /// </summary>
        public string TitleImage { get; set; }
        /// <summary>
        /// 列表描述
        /// </summary>
        public string ListDesc { get; set; }
        /// <summary>
        /// 详情描述
        /// </summary>
        public string DetailDesc { get; set; }
        /// <summary>
        /// 详情图片
        /// </summary>
        public string DetailImage { get; set; }
        /// <summary>
        /// 服务专线列表
        /// </summary>
        public List<ServiceLine> ServiceLineList { get; set; }
        /// <summary>
        /// 位置列表
        /// </summary>
        public List<Location> LocationList { get; set; }
        /// <summary>
        /// 相关服务类型
        /// </summary>
        public RelateServiceType RelatedServiceType { get; set; }
        /// <summary>
        /// 相关服务类型内容
        /// </summary>
        public string RelatedServiceContent { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///  修改人ID 
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        public ServiceModule()
        {
            CreateTime = DateTime.Now;
            Status = Status.Normal;
        }
    }
    /// <summary>
    /// 服务专线
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class ServiceLine
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string FrontTitle { get; set; }
        /// <summary>
        /// 号码
        /// </summary>
        public string CallNum { get; set; }
    }
    /// <summary>
    /// 位置
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class Location
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string FrontTitle { get; set; }
        /// <summary>
        /// 街区ID
        /// </summary>
        public int? BlockID { get; set; }
        /// <summary>
        /// 楼层id
        /// </summary>
        public int? FloorID { get; set; } = 0;
        /// <summary>
        /// 设置类型【0、公共设施；1、店铺ID；】
        /// </summary>
        public int SetType { get; set; } = 0;
        /// <summary>
        /// 公共设施
        /// </summary>
        public string Facility { get; set; }
        /// <summary>
        /// 商户ID
        /// </summary>
        public long? ShopID { get; set; }
        /// <summary>
        /// 公共设施编号（高阶版）
        /// </summary>
        public string FacilityNo { get; set; }
    }
}
