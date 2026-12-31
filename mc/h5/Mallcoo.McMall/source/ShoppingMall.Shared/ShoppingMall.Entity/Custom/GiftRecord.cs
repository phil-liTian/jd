using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 转赠记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class GiftRecord : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 转赠码，要求全局唯一
        /// </summary>
        public string GiftCode { get; set; }


        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 转赠人 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 转赠人 用户名称
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 转赠人头像
        /// </summary>
        public string SenderAvatar { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 转赠商品数量总价
        /// </summary>
        public decimal TotalPrice { get; set; }

        /// <summary>
        /// 转赠对象UID
        /// </summary>
        public long GiftUID { get; set; }


        /// <summary>
        /// 转赠对象名称
        /// </summary>
        public string GiftUserName { get; set; }

        /// <summary>
        /// 转赠对象的用户头像
        /// </summary>
        public string GiftUserAvatar { get; set; }

        /// <summary>
        /// 接收转赠时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ReceiveTime { get; set; }

        /// <summary>
        /// 转赠状态
        /// </summary>
        public GiftStatus GiftStatus { get; set; }

        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 副标题
        /// </summary>
        public string SubTitle { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GiftRecord()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }
    }
}
