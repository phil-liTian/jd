using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.CustomControls
{
    public class WYHomeControlRequest : RequestModel
    {
        public long MallID { get; set; }
    }

    public class WYHomeControlResponse : ResponseModel<List<WYHomeControlModel>>
    { }

    public class WYHomeControlModel
    {
        public string Title { get; set; }
        public int Count { get; set; }
        public Enum.CustomControl.ShowTypeEnum ShowType { get; set; }
        public Enum.CustomControl.ControlDataSourceEnum DataSource { get; set; }
        public IEnumerable<WYHomeControlDataItemModel> Items { get; set; }
    }
    public class WYHomeControlDataItemModel
    {
        public long ID { get; set; }
        public string Title { get; set; }
        public string Image { get; set; }
        /// <summary>
        /// 价格
        /// </summary>
        public decimal Price { get; set; }
        /// <summary>
        /// 商城价格
        /// </summary>
        public decimal MarketPrice { get; set; }
        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 支付金额
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 分类名
        /// </summary>
        public string CategoryName { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public string BeginTime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public string EndTime { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }
    }

    //public class WYHomeHuiModel : WYHomeControlDataItemModel
    //{
    //    public decimal Price { get; set; }
    //    public decimal OldPrice { get; set; }
    //}

    //public class WYHomeBonusGiftModel : WYHomeControlDataItemModel
    //{
    //    public long Bonus { get; set; }
    //    public decimal Amount { get; set; }
    //}

    //public class WYHomeAvtivityModel : WYHomeControlDataItemModel
    //{
    //    public List<string> Tags { get; set; }
    //}
    //public class WYHomePromotionModel : WYHomeControlDataItemModel
    //{
    //    public string BeginTime { get; set; }
    //    public string EndTime { get; set; }
    //}
}
