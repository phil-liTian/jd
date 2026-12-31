using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.LiveInfo.Request
{
    /// <summary>
    /// 创建直播间请求
    /// </summary>
    public class CreateLiveRoomRequest: BaseRequest
    {
        /// <summary>
        /// 房间名字
        /// </summary>
        public string name { get; set; }
        /// <summary>
        /// 背景图mediaID
        /// </summary>
        public string coverImg { get; set; }
        /// <summary>
        /// 直播计划开始时间（开播时间需要在当前时间的10分钟后 并且 开始时间不能在 6 个月后）
        /// </summary>
        public long startTime { get; set; }
        /// <summary>
        /// 直播计划结束时间（开播时间和结束时间间隔不得短于30分钟，不得超过24小时）
        /// </summary>
        public long endTime { get; set; }
        /// <summary>
        /// 主播昵称
        /// </summary>
        public string anchorName { get; set; }
        /// <summary>
        /// 主播微信号
        /// </summary>
        public string anchorWechat { get; set; }
        /// <summary>
        /// 分享图mediaID
        /// </summary>
        public string shareImg { get; set; }

        /// <summary>
        /// 购物直播频道封面图
        /// </summary>
        public string feedsImg { get; set; }
        /// <summary>
        /// 直播间类型 【1: 推流，0：手机直播】
        /// </summary>
        public int type { get; set; }
        /// <summary>
        /// 横屏、竖屏 【1：横屏，0：竖屏】
        /// </summary>
        public int screenType { get; set; }
        /// <summary>
        /// 是否关闭点赞 【0：开启，1：关闭】
        /// </summary>
        public int closeLike { get; set; }
        /// <summary>
        /// 是否关闭货架 【0：开启，1：关闭】
        /// </summary>
        public int closeGoods { get; set; }
        /// <summary>
        /// 是否关闭评论 【0：开启，1：关闭】
        /// </summary>
        public int closeComment { get; set; }
    }
}
