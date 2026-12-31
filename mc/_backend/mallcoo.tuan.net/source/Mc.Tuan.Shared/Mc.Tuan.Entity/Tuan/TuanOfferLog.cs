using Mc.Mall.Enum;
using Mc.Tuan.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Entity
{
    /// <summary>
    /// 团购更改记录
    /// </summary>
    [BsonIgnoreExtraElements]
    public class TuanOfferLog : IAutoIncr<long>
    {
        /// <summary>
        /// 原名称
        /// </summary>
        public string OriginalName { get; set; }
        /// <summary>
        /// 现名称
        /// </summary>
        public string CurrentName { get; set; }
        /// <summary>
        /// 原分类Id
        /// </summary>
        public long OriginalCategoryId { get; set; }
        /// <summary>
        /// 现分类Id
        /// </summary>
        public long CurrentCategoryId { get; set; }
        /// <summary>
        /// 原市场价
        /// </summary>
        public decimal OriginalMarketPrice { get; set; }
        /// <summary>
        /// 现市场价
        /// </summary>
        public decimal CurrentMarketPrice { get; set; }
        /// <summary>
        /// 原有效开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OriginalBeginTime { get; set; }
        /// <summary>
        /// 现有效开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CurrentBeginTime { get; set; }
        /// <summary>
        /// 原有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OriginalEndTime { get; set; }
        /// <summary>
        /// 现有效结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CurrentEndTime { get; set; }
        /// <summary>
        /// 原大图
        /// </summary>
        public string OriginalBigImage { get; set; }
        /// <summary>
        /// 现大图
        /// </summary>
        public string CurrentBigImage { get; set; }
        /// <summary>
        /// 原小图
        /// </summary>
        public string OriginalSmallImage { get; set; }
        /// <summary>
        /// 现小图
        /// </summary>
        public string CurrentSmallImage { get; set; }
        /// <summary>
        /// 原展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OriginalShowBeginTime { get; set; }
        /// <summary>
        /// 现展示开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CurrentShowBeginTime { get; set; }
        /// <summary>
        /// 原展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime OriainalShowEndTime { get; set; }
        /// <summary>
        /// 现展示结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CurrentShowEndTime { get; set; }
        /// <summary>
        /// 原预设购买人数
        /// </summary>
        public int OriginalPreSaled { get; set; }
        /// <summary>
        /// 现预设购买人数
        /// </summary>
        public int CurrentPreSaled { get; set; }
        /// <summary>
        /// 原排序权重
        /// </summary>
        public int OriginalWeight { get; set; }
        /// <summary>
        /// 现排序权重
        /// </summary>
        public int CurrentWeight { get; set; }
        /// <summary>
        /// 原特殊状态
        /// </summary>
        public List<Remark> OriginalRemarks { get; set; }
        /// <summary>
        /// 现特殊状态
        /// </summary>
        public List<Remark> CurrentRemarks { get; set; }

        /// <summary>
        /// 原库存
        /// </summary>
        public int OriginalStock { get; set; }
        /// <summary>
        /// 现库存
        /// </summary>
        public int CurrentStock { get; set; }

        /// <summary>
        /// 原团购价
        /// </summary>
        public decimal OriginalPrice { get; set; }
        /// <summary>
        /// 现团购价
        /// </summary>
        public decimal CurrentPrice { get; set; }

        /// <summary>
        /// 原状态
        /// </summary>
        public Status OriginalStatus { get; set; }
        /// <summary>
        /// 现状态
        /// </summary>
        public Status CurrentStatus { get; set; }

        /// <summary>
        /// 原上下架状态[1|上架，0|下架]
        /// </summary>
        public ShelfStatusType OriginalShelfStatus { get; set; }
        /// <summary>
        /// 现上下架状态[1|上架，0|下架]
        /// </summary>
        public ShelfStatusType CurrentShelfStatus { get; set; }

        /// <summary>
        /// 原详情
        /// </summary>
        public string OriginalDetail { get; set; }
        /// <summary>
        /// 现详情
        /// </summary>
        public string CurrentDetail { get; set; }
        /// <summary>
        /// 原购买须知
        /// </summary>
        public string OriginalReadme { get; set; }
        /// <summary>
        /// 现购买须知
        /// </summary>
        public string CurrentReadme { get; set; }

        /// <summary>
        /// 原限购数量
        /// </summary>
        public int OriginalBuyLimit { get; set; }
        /// <summary>
        /// 现限购数量
        /// </summary>
        public int CurrentBuyLimit { get; set; }


        [BsonId]
        public long ID { get; set; }
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 团购id
        /// </summary>
        public long TuanID { get; set; }
        /// <summary>
        /// 备注信息
        /// </summary>
        public string Message { get; set; }
        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreateID { get; set; }
        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public int Version { get; set; }

        public TuanOfferLog()
        {
            CreateTime = DateTime.Now;
        }
        /// <summary>
        /// 设置团购原始数据
        /// </summary>
        /// <param name="tuan"></param>
        public TuanOfferLog(TuanOffer tuan, TuanDetail tuanDetail) : this()
        {
            MallId = tuan.MallId;
            TuanID = tuan.ID;

            OriginalName = tuan.Name;
            OriginalCategoryId = tuan.CategoryId;
            OriginalMarketPrice = tuan.MarketPrice;
            OriginalBeginTime = tuan.BeginTime;
            OriginalEndTime = tuan.EndTime;
            OriginalBigImage = tuan.BigImage;
            OriginalSmallImage = tuan.SmallImage;
            OriginalShowBeginTime = tuan.ShowBeginTime;
            OriainalShowEndTime = tuan.ShowEndTime;
            OriginalPreSaled = tuan.PreSaled;
            OriginalWeight = tuan.Weight;
            OriginalRemarks = tuan.Remarks;
            OriginalStock = tuan.Stock;
            OriginalPrice = tuan.Price;
            OriginalStatus = tuan.Status;
            OriginalShelfStatus = tuan.ShelfStatus;
            OriginalDetail = tuanDetail.Detail;
            OriginalReadme = tuanDetail.Readme;
            OriginalBuyLimit = tuan.BuyLimit;
        }
    }
}
