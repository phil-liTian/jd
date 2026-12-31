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
    /// 私人酒窖
    /// </summary>
    [BsonIgnoreExtraElements]
    public class WineCellar : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }


        /// <summary>
        /// 寄存配置ID
        /// </summary>
        public long DepositID { get; set; }

        /// <summary>
        /// 寄存配置唯一标识
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 免费时长(单位月)
        /// </summary>
        public decimal FreeDuration { get; set; }

        /// <summary>
        /// 当前寄存配置名称
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 酒窖编号
        /// </summary>
        public string CellarNo { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 订单类型
        /// </summary>
        public ActTypeEnum ActType { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ExpireTime { get; set; }

        /// <summary>
        /// 开始续期时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? LastPayTime { get; set; }

        /// <summary>
        /// 开始回收时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? RecycleTime { get; set; }

        /// <summary>
        /// 预期开始收费时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? StartChargeTime { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }


        /// <summary>
        /// 每瓶每年服务费
        /// </summary>
        public decimal DepositFee { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        public CellarStatus CellarStatus { get; set; }



        /// <summary>
        /// 是否是转赠
        /// </summary>
        public bool IsGift { get; set; }


        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 说明，备注
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// 所有父级酒窖集合
        /// </summary>
        public List<ParentCellar> ParentCellars { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public WineCellar()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            ParentCellars = new List<ParentCellar>();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="uid"></param>
        /// <param name="userName"></param>
        public WineCellar(long uid, string userName)
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Creator = userName;
            CreatorID = uid;
            Updator = userName;
            UpdatorID = uid;
        }
    }

    /// <summary>
    /// 所有父级酒窖集合
    /// </summary>
    public class ParentCellar
    {
        /// <summary>
        /// 关联酒窖ID
        /// </summary>
        public long CellarID { get; set; }

        /// <summary>
        /// 来源 1 转赠 2 转库
        /// </summary>
        public int SourceType { get; set; }

        /// <summary>
        /// 寄存配置ID
        /// </summary>
        public long DepositID { get; set; }

        /// <summary>
        /// 寄存配置唯一标识
        /// </summary>
        public string DUniqueID { get; set; }

        /// <summary>
        /// 当前寄存配置名称
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

    }
}
