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
    /// 订单线上发货记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderOnlineDelivery : BaseEntity, Repository.IEntity.IAutoIncr<long>
    {
        public OrderOnlineDelivery()
        {
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
            Status = Mallcoo.Lib.Enum.Status.Normal;
        }



        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 提交给第三方时生成单号
        /// </summary>
        public string DeliveryOrderID { get; set; }

        /// <summary>
        /// 运单ID，下单成功时返回
        /// </summary>
        public string WaybillID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 订单ID
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发货公司
        /// </summary>
        public string DeliveryCompany { get; set; }

        /// <summary>
        /// 发货快递公司ID
        /// </summary>
        public string DeliveryID { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public long ServiceType { get; set; }

        /// <summary>
        /// 服务类型
        /// </summary>
        public string ServiceName { get; set; }

        /// <summary>
        /// 商户发件地址
        /// </summary>
        public long ShopAddressID { get; set; }

        /// <summary>
        /// 发件人
        /// </summary>
        public string FromUser { get; set; }

        /// <summary>
        /// 发件人手机号
        /// </summary>
        public string FromMobile { get; set; }

        /// <summary>
        /// 所属省份
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 所属省份名称
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 所属城市
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 所属城市名称
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 所属街区
        /// </summary>
        public int DistrictID { get; set; }

        /// <summary>
        /// 所属街区名称
        /// </summary>
        public string District { get; set; }

        /// <summary>
        /// 所属乡镇、街道
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 所属乡镇、街道名称
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }


        /// <summary>
        /// 预约上门时间
        /// </summary>
        public DateTime PreTime { get; set; }

        /// <summary>
        /// 包裹数
        /// </summary>
        public int Pakages { get; set; }

        /// <summary>
        /// 重量
        /// </summary>
        public double Weight { get; set; }

        /// <summary>
        /// 长度
        /// </summary>
        public double Length { get; set; }

        /// <summary>
        /// 宽度
        /// </summary>
        public double Width { get; set; }

        /// <summary>
        /// 高度
        /// </summary>
        public double Height { get; set; }

        /// <summary>
        /// 是否保价
        /// </summary>
        public bool Insured { get; set; }

        /// <summary>
        /// 保价金额
        /// </summary>
        public double InsuredPrice { get; set; }

        /// <summary>
        /// 微信小程序APPID
        /// </summary>
        public string WxMiniAppID { get; set; }

        /// <summary>
        /// 客户编码
        /// </summary>
        public string BizID { get; set; }

        /// <summary>
        /// 账号类型 1 商场  2 商户
        /// </summary>
        public int AccountType { get; set; }


        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 物流状态 
        /// </summary>
        public OnlineDeliveryStatus DeliveryStatus { get; set; }

    }
}
