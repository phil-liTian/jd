using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ExcelModel
{
    /// <summary>
    /// 寄存单 
    /// </summary>
    public class WineCellarExcelModel : ExcelModelBase
    {
        /// <summary>
        /// 订单号
        /// </summary>
        [ExcelField("订单号", 0)]
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        [ExcelField("定制商品名称", 1)]
        public string ProductName { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        [ExcelField("定制商品规格", 2)]
        public string SpecName { get; set; }

        /// <summary>
        /// 酒窖数量
        /// </summary>
        [ExcelField("寄存商品数（瓶）", 3)]
        public int Quantity { get; set; }

        /// <summary>
        /// 当前寄存方式
        /// </summary>
        [ExcelField("当前寄存方式", 4)]
        public string DepositItemName { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        [ExcelField("寄存开始时间", 5)]
        public string StartTime { get; set; }


        /// <summary>
        /// 寄存用户名
        /// </summary>
        [ExcelField("寄存用户名", 6)]
        public string UserName { get; set; }

        /// <summary>
        /// 寄存手机号
        /// </summary>
        [ExcelField("寄存用户手机号", 7)]
        public string Mobile { get; set; }

        /// <summary>
        /// 已累计寄存天数
        /// </summary>
        [ExcelField("已累计寄存天数", 8)]

        public int TotalDay { get; set; }

        /// <summary>
        /// 寄存超时天数
        /// </summary>
        [ExcelField("寄存超时天数", 9)]
        public string OverDay { get; set; }

        /// <summary>
        /// 续费状态
        /// </summary>
        [ExcelField("续费状态", 10)]
        public string RenewStatus { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        [ExcelField("寄存单状态", 11)]
        public string CellarStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        [ExcelField("支付方式", 12)]
        public string PayType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        [ExcelField("说明", 13)]
        public string Comment { get; set; }
    }
}
