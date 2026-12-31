using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 订单寄存配置
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CellarDepositHository : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 寄存配置ID
        /// </summary>
        public long DepositID { get; set; }

        /// <summary>
        /// 寄存配置唯一标识
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }
     
        /// <summary>
        /// 最长时效 /年
        /// </summary>
        public int EffectTime { get; set; }

        /// <summary>
        /// 寄存超时开始计费时间
        /// </summary>
        public int BillTime { get; set; }

        /// <summary>
        /// 寄存超时开始计费 时间类型
        /// </summary>
        public DateTimePeriodType BillType { get; set; }

        /// <summary>
        /// 寄存超时 回收时间
        /// </summary>
        public int RecycleTime { get; set; }

        /// <summary>
        /// 寄存超时 回收时间类型
        /// </summary>
        public DateTimePeriodType RecycleType { get; set; }

        /// <summary>
        /// 寄存即将预期 开始续费时间
        /// </summary>
        public int RenewTime { get; set; }

        /// <summary>
        /// 寄存即将预期 开始续费时间类型
        /// </summary>
        public DateTimePeriodType RenewType { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 寄存规则说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 总费用 
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }


        /// <summary>
        /// 示意图
        /// </summary>
        public string Photo { get; set; }

    
        public CellarDepositHository()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

        public CellarDepositHository(long uid, string userName)
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Creator = userName;
            CreatorID = uid;
            Updator = userName;
            UpdatorID = uid;
        }
    }
}
