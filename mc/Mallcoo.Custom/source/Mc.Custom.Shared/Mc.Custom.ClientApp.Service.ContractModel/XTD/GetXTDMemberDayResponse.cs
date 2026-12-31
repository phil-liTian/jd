
using Mc.Custom.Enum.XTD;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    public class GetXTDMemberDayResponse: ResponseModel<XTDMemberDayModel>
    {

    }

    public class XTDMemberDayModel 
    {
        /// <summary>
        /// 配置名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public PublishStatus Status { get; set; }
        /// <summary>
        /// 页面标题=>最多十个字
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 头部图片
        /// </summary>
        public string HeadPicture { get; set; }
        /// <summary>
        /// 有效期-开始
        /// </summary>
        public DateTime StartTime {  set { _start = value; } }

        private DateTime _start;
        /// <summary>
        /// 有效期-开始（时间戳）
        /// </summary>
        public long _StartTime
        {
            get 
            {
                if (_start > DateTime.MinValue) 
                {
                    return ((_start.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }

        /// <summary>
        /// 有效期-结束
        /// </summary>
        public DateTime EndTime { set { _end = value; } }

        private DateTime _end;
        /// <summary>
        /// 有效期-结束(时间戳)
        /// </summary>
        public long _EndTime
        {
            get
            {
                if (_end > DateTime.MinValue)
                {
                    return ((_end.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }
        /// <summary>
        /// 服务器当前时间
        /// </summary>
        public DateTime CurrentTime { set { current = value; } }

        private DateTime current;
        /// <summary>
        /// 服务器当前时间（时间戳）
        /// </summary>
        public long _CurrentTime
        {
            get
            {
                if (current > DateTime.MinValue)
                {
                    return ((current.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }

        /// <summary>
        /// 秒杀
        /// </summary>
        public SeckillGift SeckillGift { get; set; }
        /// <summary>
        /// 超级品牌日
        /// </summary>
        public SuperBrand SuperBrand { get; set; }
        /// <summary>
        ///超值兑换
        /// </summary>
        public ExcellentValue ExcellentValue { get; set; }
        /// <summary>
        /// 底部推荐位
        /// </summary>
        [DataMember]
        public List<RecommendedPosition> Recommendeds { get; set; }
        /// <summary>
        /// 模板ID
        /// </summary>
        public string TemplateCode { get; set; }
    }
    /// <summary>
    /// 精选秒杀
    /// </summary>
    public class SeckillGift
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题 30字
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 查看更多的链接
        /// </summary>
        public string MoreLink { get; set; }
        /// <summary>
        /// 更多优惠的链接
        /// </summary>

        public string DiscountLink { get; set; }
        /// <summary>
        ///礼品列表
        /// </summary>
        public List<GiftItem> Gifts { get; set; }

    }

    /// <summary>
    ///超级品牌
    /// </summary>
    public class SuperBrand
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题 30字
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 查看更多的链接
        /// </summary>
        public string MoreLink { get; set; }
        /// <summary>
        ///品牌列表
        /// </summary>
        public List<BrandItem> Brands { get; set; }
    }
    /// <summary>
    /// 品牌
    /// </summary>
    public class BrandItem
    {

        /// <summary>
        /// 品牌名称
        /// </summary>
        public string BrandName { get; set; }
        /// <summary>
        /// 品牌图片
        /// </summary>
        public string BrandPicture { get; set; }
        /// <summary>
        ///品牌链接
        /// </summary>
        public string BrandLink { get; set; }

        /// <summary>
        ///礼品列表
        /// </summary>
        public List<GiftItem> Gifts { get; set; }
        /// <summary>
        /// 查看更多的链接
        /// </summary>
        public string MoreLink { get; set; }

    }
    /// <summary>
    /// 超值兑换
    /// </summary>
    public class ExcellentValue
    {
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 副标题 30字
        /// </summary>
        public string SubTitle { get; set; }
        /// <summary>
        /// 按钮查看全部的链接
        /// </summary>
        public string BtnMoreLink { get; set; }
        /// <summary>
        /// 查看更多的链接
        /// </summary>
        public string MoreLink { get; set; }
        /// <summary>
        ///礼品列表
        /// </summary>
        public List<GiftItem> Gifts { get; set; }
    }
    /// <summary>
    /// 底部推荐位
    /// </summary>
    public class RecommendedPosition
    {
        /// <summary>
        /// 图片
        /// </summary>
        public string Picture { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Link { get; set; }
    }
    /// <summary>
    /// 礼品item
    /// </summary>
    public class GiftItem 
    {
        /// <summary>
        /// 礼品ID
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
        /// 库存数量
        /// </summary>
        public int StockCount { get; set; }

        /// <summary>
        /// 兑换开始时间
        /// </summary>
        public DateTime? ExchangeStartTime { set{  exchangeStartTime= value; } }

        private DateTime? exchangeStartTime;
        /// <summary>
        /// 兑换开始时间（时间戳）
        /// </summary>
        public long _ExchangeStartTime
        {
            get 
            {
                if (exchangeStartTime.HasValue) 
                {
                    return ((exchangeStartTime.Value.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                 return 0;
            }
        }
        /// <summary>
        /// 兑换结束时间
        /// </summary>
        public DateTime? ExchangeEndTime { set {  exchangeEndTime=value; } }

        private DateTime? exchangeEndTime;

        /// <summary>
        /// 兑换结束时间（时间戳）
        /// </summary>
        public long _ExchangeEndTime
        {
            get
            {
                if (exchangeEndTime.HasValue)
                {
                    return ((exchangeEndTime.Value.ToUniversalTime().Ticks - 621355968000000000) / 10000);
                }
                return 0;
            }
        }
        /// <summary>
        /// 市场价
        /// </summary>
        public double? MarketPrice { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 市场积分（原积分）
        /// </summary>
        public long MarketBonus { get; set; }
        /// <summary>
        /// 支付方式 0：全积分  1：混合支付   2.全金额
        /// </summary>
        public int PayType { get; set; }
        /// <summary>
        /// 支付金额 
        /// </summary>
        public double PayMoney { get; set; }
    }


}
