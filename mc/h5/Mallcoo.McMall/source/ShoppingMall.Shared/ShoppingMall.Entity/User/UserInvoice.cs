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
    /// 用户发票信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class UserInvoice: Repository.IEntity.IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        public long MallID { get; set; }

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
        public long AddrId { get; set; }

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

        public UserInvoice() {
            Status = Mallcoo.Lib.Enum.Status.Normal;
            CreateTime = DateTime.Now;
            InvoiceType = InvoiceIssuedType.Ordinary;
            InvoiceContent = InvoiceContentType.ProductDetail;
        }
    }
}
