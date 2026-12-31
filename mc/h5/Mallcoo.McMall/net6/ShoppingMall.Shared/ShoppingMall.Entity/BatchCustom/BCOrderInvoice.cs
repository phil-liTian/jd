using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.BatchCustom
{
    /// <summary>
    /// 批量定制单拓展表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class BCOrderInvoice : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long BCOrderTradeID { get; set; }

        /// <summary>
        /// 开票状态 暂时用于公共商品库订单 线上开发票
        /// </summary>
        public InvoiceStatusEnum InvoiceStatus { get; set; }

        /// <summary>
        /// 开票订单号
        /// </summary>
        public string InvoiceNo { get; set; }

        #region other
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }



        #endregion


        public BCOrderInvoice()
        {
        }


        public BCOrderInvoice(long mallID, long shopID, long bCOrderTradeID)
        {
            MallID = mallID;
            ShopID = shopID;
            BCOrderTradeID = bCOrderTradeID;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            InvoiceStatus = InvoiceStatusEnum.Apply;
        }

    }
}
