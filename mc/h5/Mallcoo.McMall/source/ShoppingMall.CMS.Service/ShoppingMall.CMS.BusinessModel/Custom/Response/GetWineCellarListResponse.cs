using Mallcoo.Lib.Enum;
using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetWineCellarListResponse
    {
        /// <summary>
        /// 酒窖集合
        /// </summary>
        public List<WineCellarListModel> WineCellars { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount;

        public GetWineCellarListResponse()
        {
            TotalCount = 0;
            this.WineCellars = new List<WineCellarListModel>();
        }
    }

    public class WineCellarListModel
    {
        /// <summary>
        /// 
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 订单号
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 规格名称
        /// </summary>
        public string SpecName { get; set; }

        /// <summary>
        /// 酒窖数量
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// 当前寄存方式
        /// </summary>
        public string DepositItemName { get; set; }

        /// <summary>
        /// 寄存开始时间
        /// </summary>
        public DateTime? StartTime { get; set; }

        /// <summary>
        /// 已累计寄存天数
        /// </summary>
        public int TotalDay { get; set; }

        /// <summary>
        /// 寄存超时天数
        /// </summary>
        public int OverDay { get; set; }

        /// <summary>
        /// 寄存用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 寄存手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 续费状态
        /// </summary>
        public string RenewStatus { get; set; }

        /// <summary>
        /// 酒窖状态
        /// </summary>
        public CellarStatus CellarStatus { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public PayType PayType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string Comment { get; set; }

    }



}
