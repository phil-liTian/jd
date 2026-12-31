using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.ITC
{
    public class XHGGiftConfigRequesrt : BaseMallIdRequest
    {
    }
    public class XHGGiftConfigResponse
    {
        /// <summary>
        /// Tab参数
        /// </summary>
        public List<XHGTab> Tabs { get; set; }
        /// <summary>
        /// 跳转参数
        /// </summary>
        public List<XHGGOTO> Gotos { get; set; }
    }
    public class XHGTab : BaseMallIdRequest
    {
        /// <summary>
        /// 类型
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        public long paramter { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string title { get; set; }
    }
    public class XHGGOTO
    {
        /// <summary>
        /// 0：跳转小程序
        /// 1：跳转URL
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string Title { get; set; }
        /// <summary>
        /// 小程序AppId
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
        /// 跳转路径
        /// </summary>
        public string Url { get; set; }
    }


    public class XHGHomeGiftConfigResponse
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
        public double Points { get; set; }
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
        /// <summary>
        /// 是否跳转URL
        /// </summary>
        public bool IsRedictUrl { get; set; }
    }

    public class XHGLiveRoomRequest : BaseMallIdRequest
    {
        public long RoomId { get; set; }
    }
    public class XHGLiveRoomPageRequst : BaseMallIdRequest
    {
        public PageModel PageModel { get; set; }
    }



    public class XHGLiveConfigModel
    {
        public string Title { get; set; }
        //子标题
        public string SubTitle { get; set; }
        //描述
        public string Description { get; set; }
        //Logo
        public string Logo { get; set; }
        public int Rank { get; set; }
        public long RoomId { get; set; }
        public string Url { get; set; }

        public int LiveStatus { get; set; }

    }


}
