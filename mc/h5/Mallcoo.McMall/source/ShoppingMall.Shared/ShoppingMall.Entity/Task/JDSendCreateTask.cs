using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 京东速配任务表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class JDSendCreateHistory : IEntity<string>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonRepresentation(MongoDB.Bson.BsonType.ObjectId)]
        [BsonId]
        public string ID { get; set; }


        /// <summary>
        /// 对应商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 对应商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// UID
        /// </summary>
        public long UserID { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 包裹数量
        /// </summary>
        public int WaybillCount { get; set; }

        /// <summary>
        /// 重量
        /// </summary>
        public decimal Weight { get; set; }

        /// <summary>
        /// 体积
        /// </summary>
        public decimal Volume { get; set; }

        /// <summary>
        /// 预约提货时间-开始
        /// </summary>
        public DateTime? PickUpStartTime { get; set; }

        /// <summary>
        /// 预约提货时间-结束
        /// </summary>
        public DateTime? PickUpEndTime { get; set; }

        /// <summary>
        /// 期望送达时间
        /// </summary>
        public DateTime? ExpectFinishTime { get; set; }

        /// <summary>
        /// 商品类型
        /// </summary>
        public int GoodsType { get; set; }

        /// <summary>
        /// 任务创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        #region 用户信息
        
        public string UserLongitude { get; set; }

        public string UserLatitude { get; set; }

        #endregion

        #region 门店信息

        /// <summary>
        /// 商户发货地址
        /// </summary>
        public string ShopAddress { get; set; }

        /// <summary>
        /// 商户联系人姓名
        /// </summary>
        public string ContactName { get; set; }

        /// <summary>
        /// 商户联系人电话
        /// </summary>
        public string ContactPhone { get; set; }

        /// <summary>
        /// 经度
        /// </summary>
        public string ShopLongitude { get; set; }

        /// <summary>
        ///纬度
        /// </summary>
        public string ShopLatitude { get; set; }

        /// <summary>
        /// 坐标系类型
        /// </summary>
        public string CoordinateType { get; set; }

        #endregion

        #region 商品信息

        /// <summary>
        /// 商品名称集合
        /// </summary>
        public string productNameSum { get; set; }
        #endregion

        /// <summary>
        /// 京东速配订单状态
        /// </summary>
        public JDSendStatus JDSendStatus { get; set; }

        /// <summary>
        /// 京东速配描述
        /// </summary>
        public string JDSendMark { get; set; }

        /// <summary>
        /// 重试次数
        /// </summary>
        public int JDSendRetryCount { get; set; }

        public JDSendCreateHistory()
        {
            CreateTime = DateTime.Now;
            JDSendStatus = JDSendStatus.None;
        }
    }
}
