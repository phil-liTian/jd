using Mallcoo.LiteApp.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Entity
{
    /// <summary>
    /// 直播间
    /// </summary>
    [BsonIgnoreExtraElements]
    public class LiveInfo : BaseEntity, IAutoIncr<long>
    {
        /// <summary>
        /// ID
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 小程序APPID
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 房间Id
        /// </summary>
        public long RoomId { get; set; }

        /// <summary>
        /// 房间名称
        /// </summary>
        public string RoomName { get; set; }

        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImg { get; set; }

        /// <summary>
        /// 直播间背景图微信素材Id
        /// </summary>
        public string CoverImgMediaId { get; set; }

        /// <summary>
        /// 主播昵称
        /// </summary>
        public string AnchorName { get; set; }
        /// <summary>
        /// 主播微信号
        /// </summary>
        public string AnchorWechat { get; set; }

        /// <summary>
        /// 分享图
        /// </summary>
        public string ShareImg { get; set; }

        /// <summary>
        /// 分享图微信素材Id
        /// </summary>
        public string ShareImgMediaId { get; set; }

        /// <summary>
        /// 购物直播频道封面图
        /// </summary>
        public string FeedsImg { get; set; }

        /// <summary>
        /// 购物直播频道封面图微信素材Id
        /// </summary>
        public string FeedsImgMediaId { get; set; }

        /// <summary>
        /// 直播间类型 【1: 推流，0：手机直播】
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 横屏、竖屏 【1：横屏，0：竖屏】
        /// </summary>
        public int ScreenType { get; set; }

        /// <summary>
        /// 是否关闭点赞 【0：开启，1：关闭】
        /// </summary>
        public int CloseLike { get; set; }
        /// <summary>
        /// 是否关闭货架 【0：开启，1：关闭】
        /// </summary>
        public int CloseGoods { get; set; }

        /// <summary>
        /// 是否关闭评论 【0：开启，1：关闭】
        /// </summary>
        public int CloseComment { get; set; }

        /// <summary>
        /// 直播状态
        /// </summary>
        public LiveStatus? LiveSatus { get; set; }
        /// <summary>
        /// 直播计划开始时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime StartTime { get; set; }

        /// <summary>
        /// 直播计划结束时间
        /// </summary>
        [BsonDateTimeOptions(Kind = DateTimeKind.Local)]
        public DateTime EndTime { get; set; }

        /// <summary>
        /// 商品列表
        /// </summary>
        public List<Good> Goods { get; set; }

        /// <summary>
        /// 猫酷商品列表
        /// </summary>
        public List<McGood> McGoods { get; set; }

        /// <summary>
        /// 直播间回放地址
        /// </summary>
        public List<LiveReplay> LiveReplay { get; set; }

        /// <summary>
        /// 是否存在回放
        /// </summary>
        public bool IsExistReplay { get; set; }

        /// <summary>
        /// 排序
        /// </summary>
        public int Order { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public LiveInfo()
        {
            Goods = new List<Good>();
        }
    }

    /// <summary>
    /// 商品
    /// </summary>
    public class Good
    {
        /// <summary>
        /// 封面图片
        /// </summary>
        public string CoverImg { get; set; }

        /// <summary>
        /// 商品地址
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 商品名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 商品价格
        /// </summary>
        public float Price { get; set; }

    }

    /// <summary>
    /// 直播回放
    /// </summary>
    public class LiveReplay
    {
        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime ExpireTime { get; set; }

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 回放地址
        /// </summary>
        public string MediaUrl { get; set; }
    }

    /// <summary>
    /// 猫酷商品
    /// </summary>
    public class McGood
    {
        /// <summary>
        /// 提供ID
        /// </summary>
        public int SystemId { get; set; }

        /// <summary>
        /// 商品ID
        /// </summary>
        public long GoodsId { get; set; }
    }
}
