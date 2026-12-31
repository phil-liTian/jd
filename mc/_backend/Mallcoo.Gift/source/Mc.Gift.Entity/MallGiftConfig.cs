using Mc.Gift.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.Entity
{
    /// <summary>
    /// 商场礼品兑换基础设置表
    /// </summary>
    [Serializable]
    [BsonIgnoreExtraElements]
    public class MallGiftConfig : IAutoIncr<long>
    {
        /// <summary>
        /// 主键
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        ///商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///商场名称
        /// </summary>
        public string MallName { get; set; }

        /// <summary>
        /// 是否使用轮播图
        /// </summary>
        public bool IsHasCarousel { get; set; }


        /// <summary>
        /// 是否使用积分货币
        /// </summary>
        public bool IsUseBonusCoin { get; set; }

        /// <summary>
        /// 使用货币名称
        /// </summary>
        public string CoinName { get; set; }

        /// <summary>
        /// 兑换须知
        /// </summary>
        public string ExchangeNotes { get; set; }

        /// <summary>
        /// 礼品分类是否有图
        /// </summary>
        public bool IsGiftTypeHavePhoto { get; set; }

        /// <summary>
        /// 用户单次兑换最大数量
        /// </summary>
        public int SigleExchangeMaxCount { get; set; }

        /// <summary>
        ///记录创建时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime CreateTime { get; set; }

        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }

        /// <summary>
        ///最后一次修改时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime UpdateTime { get; set; }

        /// <summary>
        ///修改人ID
        /// </summary>
        public long UpdatorID { get; set; }

        /// <summary>
        ///修改人
        /// </summary>
        public string Updator { get; set; }

        #region 2017年5月10日 新增
        /// <summary>
        /// 券过期是否退还库存
        /// </summary>
        public bool IsExpiredReturnStock { get; set; } = false;

        /// <summary>
        /// 是否退库存,退积分
        /// </summary>
        public bool IsReturnStockAndFee { get; set; } = false;
        #endregion

        /// <summary>
        /// 是否展示售罄状态
        /// </summary>
        public bool IsShowSellOut { get; set; } = false;


        #region 库存提醒
        /// <summary>
        /// 是否开启库存提醒
        /// </summary>
        public bool IsOpenStockReminder { get; set; } = false;

        /// <summary>
        /// 库存提醒配置
        /// </summary>
        public StockReminder StockReminder { get; set; }
        #endregion

        /// <summary>
        /// 是否到货通知（默认否）
        /// </summary>
        public bool IsArrivalNotice { get; set; } = false;

        #region 2018-03-21新增
        /// <summary>
        /// 支付方式(默认为积分支付)
        /// </summary>
        public GiftPayType PayType { get; set; } = GiftPayType.BonusPayment;
        #endregion

        /// <summary>
        /// 券类型(默认猫酷券)
        /// </summary>
        public CouponType CouponType { get; set; } = CouponType.MallCooCoupon;

        /// <summary>
        /// 兑换比例
        /// </summary>
        public ExchangeRate ExchangeRate { get; set; } = new ExchangeRate();

        /// <summary>
        /// 是否支持快递（默认否）
        /// </summary>
        public bool IsSupportExpress { get; set; } = false;
        #region  20210-04-16 新增首页分享
        /// <summary>
        /// 分享内容
        /// </summary>
        public ShareContent ShareContent { get; set; }
        #endregion


        #region 是否展示倒计时 2023-06-27
        /// <summary>
        /// 是否展示倒计时
        /// </summary>
        public bool IsShowCountdown { get; set; } = false;
        /// <summary>
        /// 是否在首页展示倒计时
        /// </summary>
        public bool IsShowCountdownByList { get; set; } = false;
        #endregion

        #region 图片大小配置
        /// <summary>
        /// 缩略图尺寸
        /// </summary>
        public PhotoSize ThumbnailSize { get; set; } = new PhotoSize()
        {
            Width = 375,
            Height= 375
        };

        /// <summary>
        /// 头图尺寸
        /// </summary>
        public PhotoSize PhotoSize { get; set; } = new PhotoSize()
        {
            Width = 750,
            Height = 320
        };
        #endregion

        #region AI帮写
        /// <summary>
        /// 是否展示AI帮写
        /// </summary>
        public bool IsShowAIHelpWrite { get; set; } = false;
        #endregion

        #region 防刷  
        /// <summary>
        /// 是否需要验证码
        /// </summary>
        public bool IsCaptcha { get; set; } = false;
        #endregion
    }

    /// <summary>
    /// 
    /// </summary>
    public class PhotoSize
    {
        /// <summary>
        /// 宽
        /// </summary>
        public double Width { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public double Height { get; set; }

    }
    /// <summary>
    /// 积分与现金比例
    /// </summary>
    public class ExchangeRate
    {
        /// <summary>
        /// 金额
        /// </summary>
        public double Money { get; set; }

        /// <summary>
        /// 积分
        /// </summary>
        public int Bonus { get; set; }
    }

    /// <summary>
    /// 库存提醒
    /// </summary>
    public class StockReminder
    {
        /// <summary>
        /// 数量 -- 库存低于该值是即提醒对应人员
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 人员手机号码(多个手机号码以逗号分割)
        /// </summary>
        public string MobileList { get; set; }

        /// <summary>
        /// 触发提醒开始时间
        /// </summary>
        public int StartHour { get; set; }

        /// <summary>
        /// 结束提醒时间
        /// </summary>
        public int EndHour { get; set; }

    }
}
