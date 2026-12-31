
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取转库记录Id
    /// </summary>
    public class GetRenewOrderDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        ///用户姓名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 手机号
        /// </summary>
        public string Mobile { get; set; }


        /// <summary>
        /// 寄存有效期
        /// </summary>
        public int DepositPeriod { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 是否已寄存
        /// </summary>
        public bool IsDeposit { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 属性值1名称，用于酒体
        /// </summary>
        public string Property1ValueName { get; set; }

        /// <summary>
        /// 属性值2名称，用户风味
        /// </summary>
        public string Property2ValueName { get; set; }

        /// <summary>
        /// 酒标 OrderCustomizeDetail.Type= 酒标 =>Property1 
        /// </summary>
        public string WineLabel { get; set; }


        /// <summary>
        /// 存储方式 OrderDeposit.Name 
        /// </summary>
        public string DepositName { get; set; }

        /// <summary>
        /// 图片  
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 单价 (TotalPrice-ServiceFee)/Quantity
        /// </summary>
        public double SalePrice { get; set; }

    }
}
