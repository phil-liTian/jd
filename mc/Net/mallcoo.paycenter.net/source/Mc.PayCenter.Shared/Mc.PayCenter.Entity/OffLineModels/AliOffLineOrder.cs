using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.PayCenter.Enum.OffLine;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;

namespace Mc.PayCenter.Entity.OffLineModels
{
    [BsonIgnoreExtraElements]
    public class AliOffLineOrder:IEntity<String>
    {
        public AliOffLineOrder()
        {
            CreateTime = DateTime.Now;
        }
        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 猫酷Mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 口碑用户ID
        /// </summary>
        public string BuyerUserId { get; set; }
        /// <summary>
        /// 口碑门店ID
        /// </summary>
        public string ShopId { get; set; }
        /// <summary>
        /// 口碑商圈ID
        /// </summary>
        public string AliMallId { get; set; }
        /// <summary>
        /// 口碑门店名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// 分类ID
        /// </summary>
        public string CategoryId { get; set; }
        /// <summary>
        /// 分类名称
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 卡模板ID
        /// </summary>
        public string CardTemplateId { get; set; }
        /// <summary>
        /// 卡号
        /// </summary>
        public string CardNo { get; set; }
        /// <summary>
        /// 商户提交的会员卡ID
        /// </summary>
        public string ExternalCardNo { get; set; }
        /// <summary>
        /// 交易ID
        /// </summary>
        public string TradeNo { get; set; }
        /// <summary>
        /// 总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 用户支付金额
        /// </summary>
        public double BuyerPayAmount { get; set; }
        /// <summary>
        /// 付款时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime GmtPayment { get; set; }
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string ID { get; set; }
        /// <summary>
        ///商家实收金额
        /// </summary>
        public decimal ReceiptAmount { get; set; }
        /// <summary>
        /// 商户识别类型
        /// </summary>
        public string MallCellType { get; set; }

        /// <summary>
        /// 商圈类型(1:口碑商圈,2:支付宝天猫云mall商圈)
        /// </summary>
        public int TradeAreaType { get; set; }
        /// <summary>
        ///商圈的合作伙伴id
        /// </summary>
        public string MallPid { get; set; }
        /// <summary>
        /// 交易状态1正常，-1删除
        /// </summary>
        public TradeState TradeState { get; set; }
    }
}
