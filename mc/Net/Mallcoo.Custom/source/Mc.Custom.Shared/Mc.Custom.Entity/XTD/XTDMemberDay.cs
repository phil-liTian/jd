using Mc.Custom.Entity.Community;
using Mc.Custom.Enum.XTD;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.XTD
{
    /// <summary>
    ///新天地会员日
    /// </summary>
    public class XTDMemberDay : LBaseMPEntity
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
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }
        /// <summary>
        /// 有效期-结束
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }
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
        public List<RecommendedPosition> Recommendeds { get; set; }
        /// <summary>
        /// 模板ID
        /// </summary>
        public string TemplateCode { get; set; } = "1";
        /// <summary>
        /// 页面配置
        /// </summary>
        public List<PageContentItem> PageContent { get; set; }
}
    /// <summary>
    /// 秒杀
    /// </summary>
    public class SeckillGift
    {
       
        /// <summary>
        ///礼品列表
        /// </summary>
        public List<GiftItem> Gifts { get; set; }
        /// <summary>
        /// 主标题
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

    }
    /// <summary>
    ///超级品牌
    /// </summary>
    public class SuperBrand 
    {
        /// <summary>
        /// 主标题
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
        public string  BrandName { get; set; }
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
        /// 主标题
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
        /// 按钮查看全部的链接
        /// </summary>
        public string BtnMoreLink { get; set; }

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
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public  string Picture { get; set; }
        /// <summary>
        /// 跳转链接
        /// </summary>
        public string Link { get; set; }
    }
    /// <summary>
    /// 礼品
    /// </summary>
    public class GiftItem 
    {
        /// <summary>
        /// 礼品ID
        /// </summary>
        public long  ID { get; set; }
        /// <summary>
        /// 市场积分（原积分）
        /// </summary>
        public long MarketBonus { get; set; }
        /// <summary>
        /// 原积分
        /// </summary>
        [BsonIgnore]
        public double Bonus { get; set; }
        /// <summary>
        /// 礼品名称
        /// </summary>
        [BsonIgnore]
        public string Name { get; set; }

        /// <summary>
        /// 支付方式 0：全积分  1：混合支付   2.全金额
        /// </summary>
        [BsonIgnore]
        public int PayType { get; set; }
        /// <summary>
        /// 支付金额 
        /// </summary>
        [BsonIgnore]
        public double PayMoney { get; set; }

    }
    /// <summary>
    /// 页面内容
    /// </summary>
    public class PageContentItem {
        /// <summary>
        /// 模块key
        /// </summary>
        public MemberDayModule Key { get; set; }
        /// <summary>
        /// 模块内容
        /// </summary>
        public string Content { get; set; }
    }
}
