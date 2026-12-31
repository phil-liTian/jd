using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 提货券操作日志表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class DeliveryLog : Repository.IEntity.IAutoIncr<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }

        public long MallID { get; set; }

        public long ShopID { get; set; }
        /// <summary>
        /// 提货券表ID
        /// </summary>
        public long DeliveryCouponID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 订单明细ID
        /// </summary>
        public long OrderDetailID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 操作日志类型
        /// </summary>
        public DeliveryOperationType OperationType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 操作时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OperationTime { get; set; }
        /// 操作人ID
        /// </summary>
        public long OperatorID { get; set; }
        /// <summary>
        /// 操作人姓名
        /// </summary>
        public string OperatorName { get; set; }

        public void GetRemark() {
            switch (this.OperationType)
            {
                case DeliveryOperationType.VerifyCoupon:
                    this.Remark += $"验证提货券,验证数量：{this.Quantity}";
                    break;
                case DeliveryOperationType.AutoRefunding:
                    this.Remark += $"已超时，自动退款中,退款商品数量：{this.Quantity}";
                    break;
                case DeliveryOperationType.AutoRefunded:
                    this.Remark += $"已超时，自动退款完成，退款商品数量：{this.Quantity}";
                    break;
                case DeliveryOperationType.AutoComplete:
                    this.Remark = $"已超时,商品数量：{this.Quantity}";
                    break;
                default:
                    this.Remark = "";
                    break;
            }
        }
    }
}
