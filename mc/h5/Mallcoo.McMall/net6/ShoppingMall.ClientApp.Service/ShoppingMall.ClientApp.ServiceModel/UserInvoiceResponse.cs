using Raven.Rpc.IContractModel;
using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel
{
    public class UserInvoiceResponse
    {
        public UserInvoiceResponse()
        {
            //添加默认值
            TitleType = InvoiceTitleType.Person;
            InvoiceType = InvoiceIssuedType.Ordinary;
        }

        public long ID { get; set; }

        /// <summary>
        /// 抬头类型
        /// </summary>
        public InvoiceTitleType TitleType { get; set; }

        /// <summary>
        /// 发票类型
        /// </summary>
        public InvoiceIssuedType InvoiceType { get; set; }

        /// <summary>
        /// 发票抬头
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 税号
        /// </summary>
        public string TaxNO { get; set; }

        /// <summary>
        /// 邮箱
        /// </summary>
        public string Email { get; set; }

        /// <summary>
        /// 用户地址库关联id
        /// </summary>
        public long AddrId { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        ///  邮寄地址
        /// </summary>
        public string Address { get; set; }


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
    }
}
