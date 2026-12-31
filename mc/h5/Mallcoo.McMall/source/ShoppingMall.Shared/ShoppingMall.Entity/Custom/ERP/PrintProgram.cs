using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 产线配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class PrintProgram :Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 本地打印中心编号
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 产线名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 区域编号
        /// </summary>
        public string AreaNo { get; set; }

        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }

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
        public DateTime? UpdateTime { get; set; }
        /// <summary>
        /// 状态[1、正常；0、冻结；-1、删除]
        /// </summary>
        public long Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public PrintProgram()
        {
            Status =1;
            CreateTime=DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
