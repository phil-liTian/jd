using System;
using System.Collections.Generic;
using System.Text;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO.WxMiniApp.Model
{
    public  class MallWxMiniAppVersionModel
    {
        /// <summary>
        /// 商场id
        /// </summary>
        public long MallID{ get; set; }

        /// <summary>
        /// 微信小程序appId
        /// </summary>
        public string AppID { get; set; }
        /// <summary>
        /// 发布系统ID
        /// </summary>
        public long MiniAppId { get; set; }

        /// <summary>
        /// 小程序的版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 发布时间
        /// </summary>
        public DateTime ReleaseTime { get; set; }

        /// <summary>
        /// 发布类型
        /// </summary>
        public int ReleaseType { get; set; }
    }
}
