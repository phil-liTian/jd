using Mallcoo.Lib.Enum;
using MongoDB.Bson.Serialization.Attributes;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity.Custom
{
    /// <summary>
    /// 酒窖发货明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CellarDeliveryDetail : BaseEntity, Repository.IEntity.IEntity<long>, Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 发货单号
        /// </summary>
        public string DeliveryNo { get; set; }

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
        /// 定制订单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 定制订单明细ID
        /// </summary>
        public long COrderDetailID { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 所属省id
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductPhoto { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区ID
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 乡镇、街道ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇、街道名称
        /// </summary>
        public string Town { get; set; }
        /// <summary>
        /// 收货地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 邮编
        /// </summary>
        public string ZipCode { get; set; }

        /// <summary>
        /// 物流公司编号
        /// </summary>
        public string ExpressComCode { get; set; }
        /// <summary>
        /// 物流公司名
        /// </summary>
        public string ExpressComName { get; set; }
        /// <summary>
        /// 快递单号
        /// </summary>
        public string ExpressNumber { get; set; }

        /// <summary>
        /// 发货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ShipTime { get; set; }

        /// <summary>
        /// 收货时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? ReceiptTime { get; set; }

        /// <summary>
        /// 发货数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 配送状态
        /// </summary>
        public CDeliveryStatus DeliveryStatus { get; set; }


        /// <summary>
        /// 配送方式
        /// </summary>
        public TransportFormType TransportFormType { get; set; }

        /// <summary>
        /// 是否更改更新配置
        /// </summary>
        public bool ChangeCustomize { get; set; }

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

        /// <summary>
        /// 发货商品明细
        /// </summary>
        public List<CustomOrderSkuDTO> CustomOrderSkuList { get; set; }



        /// <summary>
        /// 快递面单重新打印【1、需重新打印】
        /// </summary>
        public int ExpressReprint { get; set; } = 0;


        /// <summary>
        /// 生产车间
        /// </summary>
        public WorkShopEnum WorkShopType { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        /// <returns></returns>
        public string Address()
        {

            var arr = new List<string>();
            if (!string.IsNullOrWhiteSpace(this.Province))
            {
                arr.Add(this.Province);
            }
            if (!string.IsNullOrWhiteSpace(this.City))
            {
                arr.Add(this.City);
            }
            if (!string.IsNullOrWhiteSpace(this.District))
            {
                arr.Add(this.District);
            }
            if (!string.IsNullOrWhiteSpace(this.Town))
            {
                arr.Add(this.Town);
            }
            if (!string.IsNullOrWhiteSpace(this.ReceiveAddress))
            {
                arr.Add(this.ReceiveAddress);
            }
            return string.Join(",", arr);

        }

        /// <summary>
        /// 
        /// </summary>
        public CellarDeliveryDetail()
        {
            Status = Status.Normal;
            CustomOrderSkuList = new List<CustomOrderSkuDTO>();
        }
    }

    /// <summary>
    /// 发货商品明细
    /// </summary>
    [BsonIgnoreExtraElements]
    public class CustomOrderSkuDTO
    {
        /// <summary>
        /// 商品ID
        /// </summary>
        public long ProductID { get; set; }

        /// <summary>
        /// 商品属性值Ids
        /// </summary>
        public string PropertyValueIds { get; set; }

        /// <summary>
        /// 商品SKU编码
        /// </summary>
        public string ProductSpecCode { get; set; }

        /// <summary>
        /// 订单商品明细ID
        /// </summary>
        public long CustomOrderSkuID { get; set; }

        /// <summary>
        /// 对应仓库编号
        /// </summary>
        public string WareHouseNum { get; set; }

        /// <summary>
        ///  对应仓库货架编号
        /// </summary>
        public string ShelfNum { get; set; }

        /// <summary>
        ///  对应仓库货架网格编号
        /// </summary>
        public string GridNum { get; set; }

        /// <summary>
        ///  商品码编号
        /// </summary>
        public string BarCode { get; set; }
    }
}
