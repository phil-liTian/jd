using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.WechatEnity.Privacy
{
    /// <summary>
    /// 申请接口
    /// </summary>
    public class ApplyPrivacyInterfaceRequest : BaseRequest
    {
        /// <summary>
        /// 申请的 api 英文名，例如wx.choosePoi，严格区分大小写
        /// </summary>
        public string api_name { get; set; }
        /// <summary>
        /// 申请说原因，不超过300个字符；需要以utf-8编码提交，否则会出现审核失败
        /// </summary>
        public string content { get; set; }
        /// <summary>
        /// (辅助网页)例如，上传官网网页链接用于辅助审核
        /// </summary>
        public List<string> url_list { get; set; }
        /// <summary>
        /// (辅助图片)填写图片的url ，最多10个
        /// </summary>
        public List<string> pic_list { get; set; }
        /// <summary>
        /// (辅助视频)填写视频的链接 ，最多支持1个；视频格式只支持mp4格式
        /// </summary>
        public List<string> video_list { get; set; }

    }
}
