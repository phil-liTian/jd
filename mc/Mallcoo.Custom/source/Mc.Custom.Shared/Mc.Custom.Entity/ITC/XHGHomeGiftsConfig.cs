using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.Entity.ITC
{
    public class XHGHomeGiftsConfig : LBaseMPEntity
    {
        /// <summary>
        /// 类型
        /// 0活动、1礼品
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Img { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public int Points { get; set; }
        /// <summary>
        /// 是否跳转URL
        /// </summary>
        public bool IsRedictUrl { get; set; }
        /// <summary>
        /// 权重
        /// </summary>
        public double weight { get; set; }
        /// <summary>
        /// 小程序appid
        /// </summary>
        public string AppId { get; set; }
        /// <summary>
        /// 小程序跳转路径
        /// </summary>
        public string Path { get; set; }
        /// <summary>
        /// 小程序扩展参数
        /// </summary>
        public string extraData { get; set; }
        /// <summary>
        /// 礼品跳转Url
        /// </summary>
        public string Url { get; set; }
    }
    /// <summary>
    /// 直播组件 
    /// </summary>
    public class XHGLiveConfig : LBaseMPEntity
    {
        //标题
        public string Title { get; set; }
        //子标题
        public string SubTitle { get; set; }
        //描述
        public string Description { get; set; }
        //Logo
        public string Logo { get; set; }
        public int Rank { get; set; }
        public XHGLiveRoom Room { get; set; }


    }

    public class XHGLiveRoom
    {
        public long RoomId { get; set; }
        public string RoomName { get; set; }

    }
}
