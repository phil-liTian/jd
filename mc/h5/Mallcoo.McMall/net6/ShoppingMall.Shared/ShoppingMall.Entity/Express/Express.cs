using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Express;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 物流
    /// </summary>
    [BsonIgnoreExtraElements]
    public class Express : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        ///自增主键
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
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }
        /// <summary>
        /// 订单编号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 退款单ID
        /// </summary>
        public long ReturnOrderID { get; set; }

        /// <summary>
        /// 退款单号
        /// </summary>
        public string RefundNo { get; set; }

        /// <summary>
        /// 快递公司编号
        /// </summary>
        public string CompanyCode { get; set; }
        /// <summary>
        /// 快递公司名称
        /// </summary>
        public string CompanyName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }
        /// <summary>
        /// 快递单当前的状态
        /// </summary>
        public ExpressCurrentStatus CurrentStatus { get; set; }
        ///// <summary>
        ///// 快递单当前的状态名称 在途；揽件；疑难；签收；
        ///// </summary>
        //public string StateName { get; set; }
        /// <summary>
        /// 接口返回消息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        /// 查询结果状态
        /// </summary>
        public ExpressCheckStatus CheckStatus { get; set; }
        /// <summary>
        /// 失败次数，该单据创建时间推后30天内失败的次数
        /// </summary>
        public int ErrorNumber { get; set; }
        /// <summary>
        /// 发货地
        /// </summary>
        public string AddressFrom { get; set; }
        /// <summary>
        /// 收货地
        /// </summary>
        public string AddressTo { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 物流来源类型 1电商
        /// </summary>
        public SourceType SourceType { get; set; }

        /// <summary>
        /// 最后物流记录
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime LastFollowTime { get;set; }

        /// <summary>
        /// 最后物流跟踪记录
        /// </summary>
        public string LastFollow { get; set; }

        #region other
        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreatorID { get; set; }
        /// <summary>
        /// 创建人姓名
        /// </summary>
        public string CreatorName { get; set; }
        /// <summary>
        /// 修改人编号
        /// </summary>
        public long? UpdatorID { get; set; }
        /// <summary>
        /// 修改人姓名
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime { get; set; }
        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public Express()
        {
            CurrentStatus = ExpressCurrentStatus.OnWay;
            CheckStatus = ExpressCheckStatus.NoResults;
            CreateTime = DateTime.Now;
        }
    }
}
