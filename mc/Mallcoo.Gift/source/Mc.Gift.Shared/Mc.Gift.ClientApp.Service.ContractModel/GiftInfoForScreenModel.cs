using Mc.Gift.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.ClientApp.Service.ContractModel
{
    /// <summary>
    /// 大屏返回值
    /// </summary>
    public class GiftInfoForScreenModel
    {
        /// <summary>
        /// 自增ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 礼品名称
        /// </summary>
        public string Name { get; set; }


        /// <summary>
        /// 礼品图片
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 当前 库存数量
        /// </summary>
        public int StockCount { get; set; }

        /// <summary>
        /// 已兑换数
        /// </summary>
        public int ExchangedCount { get; set; }

        /// <summary>
        /// 已领取数
        /// </summary>
        public int ReceivedCount { get; set; }

        /// <summary>
        /// 限购数量
        /// </summary>
        public int MaxChangeCount { get; set; }

        /// <summary>
        /// 是否有缩略图
        /// </summary>
        public bool IsHaveThumbnail { get; set; }

        /// <summary>
        /// 缩略图
        /// </summary>
        public string Thumbnail { get; set; }

        /// <summary>
        /// 市场价
        /// </summary>
        public double? MarketPrice { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public int PayType { get; set; }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double PayMoney { get; set; }
        /// <summary>
        /// 是否显示已售出库存
        /// </summary>
        public bool IsNotShowSellStock { get; set; }

        /// <summary>
        /// 单次最大兑换个数
        /// </summary>
        public int SingleExchangeCount { get; set; }
        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public DateTime? ExchangeStartTime { get; set; }

        /// <summary>
        /// 兑换结束时间  
        /// </summary>
        public DateTime? ExchangeEndTime { get; set; }

        #region 2019年9月24日 新增会员优惠价
        /// <summary>
        /// 是否仅限会员购买
        /// </summary>
        public bool? IsNeedCard { get; set; } = false;
        /// <summary>
        /// 是否开启会员优惠价
        /// </summary>
        public bool IsOpenDiscount { get; set; } = false;
        ///// <summary>
        ///// 会员优惠价
        ///// </summary>
        //public List<DiscountPriceModel> DiscountPrices { get; set; }
        /// <summary>
        ///参与商场会员卡类型
        /// </summary>
        public List<MallCardTypeModel> MallCardTypeList { get; set; }
        /// <summary>
        /// 会员优惠价
        /// </summary>
        public List<DiscountPriceDetailModel> DiscountPrices { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double DiscountBonus
        {
            get
            {
                if (IsOpenDiscount && DiscountPrices != null)
                {
                    var min = DiscountPrices.OrderBy(e => e.Bonus).ThenBy(e => e.Price).FirstOrDefault();
                    if (min != null)
                    {
                        DiscountPayMoney = min.Price;
                        return min.Bonus;
                    }
                }
                else
                {
                    DiscountPayMoney = PayMoney;
                }
                return Bonus;
            }
        }

        /// <summary>
        /// 支付金额
        /// </summary>
        public double DiscountPayMoney { get; set; } = 0;

        /// <summary>
        /// 是否付费会员优惠价
        /// </summary>
        public bool IsVipPrice
        {
            get
            {
                if (IsNeedCard.HasValue && IsNeedCard.Value)
                {
                    return MallCardTypeList.All(e => e.IsVipCard);
                }
                return false;
            }
        }
        /// <summary>
        /// 是否符合新用户专享
        /// 如果该礼品没有新用户专享 则默认true
        /// 如果没有查到该用户的会员信息 则默认false
        /// </summary>
        public bool NewPeopleGift { get; set; }
        /// <summary>
        /// 是否可兑换
        /// </summary>
        public bool IsCanExchange { get; set; }
        /// <summary>
        /// 物流方式
        /// </summary>
        public ExpressType ExpressType { get; set; } = ExpressType.SelfPickUp;
        #endregion
    }

    /// <summary>
    /// 查询礼品列表入参（用于大屏）
    /// </summary>
    public class GiftInfoListForScreenRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 搜索字段 1：最新(日期倒序) 2：最热（权重倒叙）  
        /// </summary>
        public int? SearchType { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public int PageIndex { get; set; } = 1;
        /// <summary>
        /// 
        /// </summary>
        public int PageSize { get; set; } = 10;
        /// <summary>
        /// key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }
    /// <summary>
    /// 查询礼品列表出参(用于大屏)
    /// </summary>
    public class GiftInfoListForScreenResponse : ResponseModel<List<GiftInfoForScreenModel>>
    { 
    
    }
}
