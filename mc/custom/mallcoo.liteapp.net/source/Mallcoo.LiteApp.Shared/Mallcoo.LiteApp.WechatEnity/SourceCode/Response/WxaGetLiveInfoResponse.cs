using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity
{
    public class WxaGetLiveInfoResponse : BaseResponse
    {
        public List<Room> room_info { get; set; }

        public int total { get; set; }

        public List<Replay> live_replay { get; set; }
    }

    public class Room
    {
        /// <summary>
        /// 房间名称
        /// </summary>
        public string name { get; set; }

        /// <summary>
        /// 封面
        /// </summary>
        public string cover_img { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string share_img { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string feeds_img { get; set; }

        /// <summary>
        /// 计划开始时间
        /// </summary>
        public long start_time { get; set; }

        /// <summary>
        /// 计划结束时间
        /// </summary>
        public long end_time { get; set; }

        /// <summary>
        /// 主播性名
        /// </summary>
        public string anchor_name { get; set; }

        /// <summary>
        /// 主播头像
        /// </summary>
        public string anchor_img { get; set; }

        /// <summary>
        /// 房间Id
        /// </summary>
        public int roomid { get; set; }

        /// <summary>
        /// 直播状态
        /// </summary>
        public int live_status { get; set; }

        /// <summary>
        /// 商品列表
        /// </summary>
        public List<Good> goods { get; set; }

    }

    public class Good
    {
        /// <summary>
        /// 产品图片
        /// </summary>
        public string cover_img { get; set; }

        /// <summary>
        /// 地址
        /// </summary>
        public string url { get; set; }

        /// <summary>
        /// 价格
        /// </summary>
        public long price { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string name { get; set; }
    }

    public class Replay
    {
        /// <summary>
        /// 回放视频 url 过期时间
        /// </summary>
        public DateTime expire_time { get; set; }

        /// <summary>
        /// 回放时间创建时间
        /// </summary>
        public DateTime create_time { get; set; }

        /// <summary>
        /// 回放视频
        /// </summary>
        public string media_url { get; set; }
    }
}
