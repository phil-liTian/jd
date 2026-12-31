using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom.ERP
{
    /// <summary>
    /// 
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WarehousingRecordOperate : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 入库记录ID
        /// </summary>
        public long RecordId { get; set; }
        /// <summary>
        /// 操作类型【枚举 BarCodeOperateType】
        /// </summary>
        public int OperateType { get; set; }
        /// <summary>
        /// 单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 物流类型 0：顺丰，1：京东快递，2：京东快运
        /// </summary>
        public int ExpressType { get; set; }
        /// <summary>
        /// 快递母单号
        /// </summary>
        public string WaybillNo { get; set; }
        /// <summary>
        /// 快递子单号
        /// </summary>
        public string WaybillSubNo { get; set; }
        /// <summary>
        /// 收货人
        /// </summary>
        public string Consignee { get; set; }
        /// <summary>
        /// 收货人电话
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 收货人地址
        /// </summary>
        public string Address { get; set; }
        /// <summary>
        /// 修改前
        /// </summary>
        public string OldData { get; set; }
        /// <summary>
        /// 修改后
        /// </summary>
        public string NewData { get; set; }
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
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdatorID { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 最后修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public long Status { get; set; }
        /// <summary>
        /// 无参构造
        /// </summary>
        public WarehousingRecordOperate()
        {
            Status = 1;
            CreateTime = DateTime.Now;
        }

    }
}
