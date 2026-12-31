using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 打印任务
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PrintTask : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopId { get; set; }
        /// <summary>
        /// 关联ID
        /// </summary>
        public string RefId { get; set; }
        /// <summary>
        /// 关联ID--用于定制单修改
        /// </summary>
        public string OrderID { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string AreaNo { get; set; }
        /// <summary>
        /// 打印单类别[1:邮寄单,2:寄存单,3:移库单,4:出库单,5:酒标,6:快递面单;9、预打印酒标]
        /// </summary>
        public int PrintType { get; set; }
        /// <summary>
        /// 任务状态[1:待处理,2:处理中,3:处理失败，4:处理完成]
        /// </summary>
        public int TaskStatus { get; set; }
        /// <summary>
        /// 执行次数
        /// </summary>
        public int Count { get; set; }
        /// <summary>
        /// 任务描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 模板参数
        /// </summary>
        public string TemplateArg { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 修改人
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
        /// <summary>
        /// 状态[1、正常；0、冻结；-1、删除]
        /// </summary>
        public long Status { get; set; }
        /// <summary>
        /// 用于记录产线下线更改
        /// </summary>
        public string Remark { get; set; }

    }
}
