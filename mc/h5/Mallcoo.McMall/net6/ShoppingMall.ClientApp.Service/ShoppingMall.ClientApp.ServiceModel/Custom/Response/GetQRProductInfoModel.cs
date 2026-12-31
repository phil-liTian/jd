using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.ServiceModel.Custom.Response
{
    /// <summary>
    /// 获取私定二维码商品信息
    /// </summary>
    public class GetQRProductInfoModel
    {
        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 商品图片
        /// </summary>
        public string ProductImg { get; set; }

        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBody { get; set; }

        /// <summary>
        /// 酒体描述
        /// </summary>
        public string WineBodyDesc { get; set; }

        /// <summary>
        /// 酒体示意图
        /// </summary>
        public string WineBodyImg { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string WineRelish { get; set; }

        /// <summary>
        /// 风味口感
        /// </summary>
        public string WineRelishFlavor { get; set; }

        /// <summary>
        ///风味描述
        /// </summary>
        public string WineRelishDesc { get; set; }

        /// <summary>
        /// 风味示意图
        /// </summary>
        public string WineRelisImg { get; set; }

        /// <summary>
        /// 寄语标题
        /// </summary>
        public string WishTitle { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WishContent{ get; set; }

        /// <summary>
        /// 酒标名称
        /// </summary>
        public string WineLabel { get; set; }

        /// <summary>
        /// 是否可以领券
        /// </summary>
        public bool CanCollect { get; set; }


        /// <summary>
        /// 数据概览
        /// </summary>
        public CurveOverViewModel OverView { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public GetQRProductInfoModel()
        {
            OverView = new CurveOverViewModel();
        }
    }

    /// <summary>
    /// 交易曲线
    /// </summary>
    public class CurveOverViewModel {

        /// <summary>
        /// 商品码
        /// </summary>
        public string BarCode { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string Batch { get; set; }

        /// <summary>
        /// 原价
        /// </summary>
        public decimal SalePrice { get; set; }

        /// <summary>
        /// 原价涨幅率
        /// </summary>
        public decimal SalePriceIncRate { get; set; }

        /// <summary>
        /// 指导价
        /// </summary>
        public decimal GuidePrice { get; set; }

        /// <summary>
        /// 指导价增值
        /// </summary>
        public decimal GuideInc { get; set; }

        /// <summary>
        /// 指导价增值率
        /// </summary>
        public decimal GuideIncRate { get; set; }

        /// <summary>
        /// 已售数量
        /// </summary>
        public int SaleQty { get; set; }

        /// <summary>
        /// 批次限量
        /// </summary>
        public long BatchQty { get; set; }

        /// <summary>
        /// 存储数量
        /// </summary>
        public int DepositQty { get; set; }

        /// <summary>
        ///  存酒率
        /// </summary>
        public decimal DepositRate { get; set; }

        /// <summary>
        /// 购买日期 yyyy.MM.dd
        /// </summary>
        public string OrderDate { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public CurveOverViewModel()
        {
           
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="barCode"></param>
        public CurveOverViewModel(string barCode)
        {
          
            BarCode = barCode;
            if (!string.IsNullOrEmpty(barCode)) {
                Batch = barCode.Substring(0, barCode.Length - 4);
                Batch = Batch.Substring(Batch.Length - 3, 3);
            }
        }
    }
}
