using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    [BsonIgnoreExtraElements]
    public class Distributer : Repository.IEntity.IEntity<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 分销员ID，入猫管家登陆的MP用户ID，或分销的电商用户ID
        /// </summary>
        public long DistributerID { get; set; }

        /// <summary>
        /// 分销员名称
        /// </summary>
        public string Distributor { get; set; }

        /// <summary>
        /// 分销员码
        /// </summary>
        public string DistributerNo { get; set; }
        
        /// <summary>
        /// 分销员类型
        /// </summary>
        public DistributerType DistributerType { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }

        #region 统计数据
        
        /// <summary>
        /// 累计客户数 - 所有下单并支付成功的客户（按UID去重）
        /// </summary>
        public long TotalCustomer { get; set; }

        /// <summary>
        /// 累计分销商品数 - 所有下单并支付成功的sku 
        /// 1、按sku去重统计 
        /// 2、退款/售后 不扣减 
        /// 3、触发活动补贴上限限制、单人补贴上限限制的需要统计
        /// </summary>
        public long TotalDisProducts { get; set; }

        /// <summary>
        /// 累计订单数 - 所有下单并支付成功的原始订单
        /// </summary>
        public long TotalDisOrders { get; set; }

        /// <summary>
        /// 累计佣金总计 - 下单并支付成功后计算出来的佣金总计，退款不退该佣金总计
        /// </summary>
        public decimal TotalIncome { get; set; }

        /// <summary>
        /// 实际收入 -  维权期后解冻后的佣金总和
        /// </summary>
        public decimal RealIncome { get; set; }

        /// <summary>
        /// 待结算收入 维权期内有效的佣金总和 1. 剔除掉退款部分佣金 
        /// </summary>
        public decimal UnSettledIncome { get; set; }

        #endregion

        #region other
        /// <summary>
        /// 状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 记录创建人ID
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
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public Distributer()
        {
            CreateTime = DateTime.Now;
            UpdateTime = CreateTime;
            Status = Status.Normal;
        }
    }
}
