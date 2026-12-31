using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Inventory
{
    /// <summary>
    /// 归还库存任务表（积分商城用）
    /// 注：之所以在 InventoryReturn 表之外额外建了张结构一样的 InventoryReturnNew ，是因为mysql分库了，所以退还库存要区分开
    /// </summary>
    [BsonIgnoreExtraElements]
    public class InventoryReturnNew : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 商户自定义编号
        /// </summary>
        public string ShopCode { get; set; }

        /// <summary>
        /// 第三方接口类型
        /// </summary>
        public InventoryThirdType ThirdType { get; set; }

        /// <summary>
        /// 退换商品信息
        /// </summary>
        public List<ReturnItem> ReturnItemList { get; set; }

        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 会员号
        /// </summary>
        public string VipCode { get; set; }

        #region 第三方接口调用相关
        /// <summary>
        /// 执行次数（用于第三方接口重复调用）
        /// </summary>
        public int ExecuteCount { get; set; }

        /// <summary>
        /// 请求第三方接口数据
        /// </summary>
        public string Request { get; set; }

        /// <summary>
        /// 第三方接口返回数据
        /// </summary>
        public string Response { get; set; }
        #endregion

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        //备注
        public string Remark { get; set; }

        public InventoryReturnNew()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;

            ExecuteCount = 0;
            ReturnItemList = new List<ReturnItem>();
        }
    }
}
