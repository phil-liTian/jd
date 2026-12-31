using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 网上售票电影院配置表
    /// </summary>
    [BsonIgnoreExtraElements]
    public class MovieCinema : IAutoIncr<long>
    {
        /// <summary>
        /// 自增主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID;

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID;

        /// <summary>
        /// 影院编码ID
        /// </summary>
        public string CinemaID;

        /// <summary>
        /// 影院配置类型(访问自己接口|0,访问webView|1)
        /// </summary>
        public MovieCinemaType MovieCinemaType;

        /// <summary>
        /// 电影第三方接口类型，票务公司
        /// </summary>
        public MovieInterfaceType? MovieInterfaceType;

        /// <summary>
        /// 是否支持会员系统接口
        /// </summary>
        public bool IsSuportMemberAPI;

        /// <summary>
        /// webView访问地址(只有配置类型为webview时才会有值)
        /// </summary>
        public string WebViewUrl;

        /// <summary>
        /// 是否可以购买电影票
        /// </summary>
        public bool IsCanBuyTickets;

        /// <summary>
        /// 电影手续费列表
        /// </summary>
        public List<Fee> HandleFeeList;

        /// <summary>
        /// 帮助图片地址
        /// </summary>
        public string HelpPhotoUrl;

        /// <summary>
        /// 票价折扣(单位:%,如果为0则不打折扣)
        /// </summary>
        public double Discount;

        /// <summary>
        /// 授权时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime ValidPeriod;

        /// <summary>
        /// 影院配置信息(从第三方接口读取)
        /// </summary>
        public CinemaConfig CinemaConfig;

        /// <summary>
        /// 创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime;

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID;

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator;

        /// <summary>
        /// 更新人id
        /// </summary>
        public long UpdatorID;

        /// <summary>
        /// 更新人
        /// </summary>
        public string UpdatorName;

        /// <summary>
        /// 更新时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime? UpdateTime;

        /// <summary>
        /// 影院合作商类型，0|暂无,1|鼎新,2|格瓦拉,3|金逸
        /// add by fmf@20140508
        /// </summary>
        public MovieCinemaPartnerType PartnerType;

        /// <summary>
        /// 金逸区域编号
        /// </summary>
        public string JinYiAreaNo;

        /// <summary>
        /// 
        /// </summary>
        public MovieCinema()
        {
            this.Discount = 0;
            this.HandleFeeList = new List<Fee>();
            this.CreateTime = DateTime.Now;
            this.PartnerType = MovieCinemaPartnerType.NoPartner;
            this.IsCanBuyTickets = false;
        }

        /// <summary>
        /// 影院配置
        /// </summary>
        /// <param name="config"></param>
        /// <param name="shopID"></param>
        /// <param name="mallID"></param>
        /// <param name="cinemaID"></param>
        public MovieCinema(CinemaConfig config, long shopID = 0, long mallID = 0, long cinemaID = 0)
        {
            this.Discount = 0;
            this.ShopID = shopID;
            this.MallID = mallID;
            this.CinemaConfig = config;
            this.HandleFeeList = new List<Fee>();
            this.CreateTime = DateTime.Now;
            this.PartnerType = MovieCinemaPartnerType.DingXin;
        }
    }
}
