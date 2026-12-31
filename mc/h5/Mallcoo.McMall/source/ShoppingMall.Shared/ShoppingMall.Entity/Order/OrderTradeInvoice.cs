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
    /// 发票
    /// </summary>
    [BsonIgnoreExtraElements]
    public class OrderTradeInvoice : Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场Id
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 订单交易ID（支付用）
        /// </summary>
        public long OrderTradeID { get; set; }

        /// <summary>
        /// 如果是正比交易单 此字段为0  只有是订单的时候才会有值
        /// </summary>
        public long OrderID { get; set; }

        /// <summary>
        /// 发票抬头
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 抬头类型
        /// </summary>
        public InvoiceTitleType TitleType { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoiceIssuedType InvoiceType { get; set; }

        /// <summary>
        /// 发票内容
        /// </summary>
        public InvoiceContentType InvoiceContent { get; set; }

        /// <summary>
        /// 税号
        /// </summary>
        public string TaxNO { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        #region 邮寄地址

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverTel { get; set; }

        /// <summary>
        /// 省份ID
        /// </summary>
        public int ProvinceID { get; set; }

        /// <summary>
        /// 省份
        /// </summary>
        public string Province { get; set; }

        /// <summary>
        /// 城市ID
        /// </summary>
        public int CityID { get; set; }

        /// <summary>
        /// 城市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 区ID
        /// </summary>
        public int DistrictID { get; set; }
        /// <summary>
        /// 区
        /// </summary>
        public string District { get; set; }
        /// <summary>
        /// 乡镇ID
        /// </summary>
        public int TownID { get; set; }

        /// <summary>
        /// 乡镇
        /// </summary>
        public string Town { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }

        /// <summary>
        ///用户地址库Id
        /// </summary>
        public long AddrID { get; set; }

        #endregion

        #region 企业信息

        /// <summary>
        /// 企业地址
        /// </summary>
        public string CompanyAddress { get; set; }

        /// <summary>
        /// 企业电话
        /// </summary>
        public string CompanyMobile { get; set; }

        /// <summary>
        /// 开户银行
        /// </summary>
        public string CompanyBank { get; set; }

        /// <summary>
        /// 银行账户
        /// </summary>
        public string BackAccount { get; set; }
        #endregion


        #region other

        /// <summary>
        /// 状态
        /// </summary>
        public Mallcoo.Lib.Enum.Status Status { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 更新者ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        /// 更新者姓名
        /// </summary>
        public string Updator { get; set; }

        /// <summary>
        /// 更新时间
        /// </summary>
        public DateTime UpdateTime { get; set; }

        #endregion

        public OrderTradeInvoice()
        {

            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            InvoiceType = InvoiceIssuedType.Ordinary;
            InvoiceContent = InvoiceContentType.ProductDetail;
        }
    }
}
