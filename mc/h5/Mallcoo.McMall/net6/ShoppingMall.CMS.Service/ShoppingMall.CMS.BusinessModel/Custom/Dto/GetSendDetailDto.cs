using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 获取发货商品信息
    /// </summary>
    public class GetSendDetailDto
    {
        /// <summary>
        /// 定制单ID
        /// </summary>
        public long COrderID { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// 数量(剩余实际数量)
        /// </summary>
        public int Quantity { get; set; }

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
        /// 图片  
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 单价 (TotalPrice-ServiceFee)/Quantity
        /// </summary>
        public double SalePrice { get; set; }

        /// <summary>
        /// 单价积分 TotalPoints/Quantity
        /// </summary>
        public double SalePoints { get; set; }
    }

    /// <summary>
    /// 发货商品页
    /// </summary>
    public class GetSendModel { 
    
        /// <summary>
        /// 商品列表
        /// </summary>
        public List<GetSendDetailDto> List { get; set; }

        /// <summary>
        /// 收货人
        /// </summary>
        public string Receiver { get; set; }

        /// <summary>
        /// 收货人电话
        /// </summary>
        public string ReceiverPhone { get; set; }

        /// <summary>
        /// 收货人地址
        /// </summary>
        public string ReceiveAddress { get; set; }

        /// <summary>
        /// 快递公司信息
        /// </summary>
        public List<WaybillNoInfo> WaybillNoList { get; set; }

        public GetSendModel() {
            List = new List<GetSendDetailDto>();
        }
    }

    public class WaybillNoInfo {

        /// <summary>
        ///  快递公司Id
        /// </summary>
        public long ExpressCompanyID { get; set; }

        /// <summary>
        /// 快递公司
        /// </summary>
        public string ExpressCompanyName { get; set; }

        /// <summary>
        /// 快递编号
        /// </summary>
        public string ExpressNo { get; set; }
    }
}
