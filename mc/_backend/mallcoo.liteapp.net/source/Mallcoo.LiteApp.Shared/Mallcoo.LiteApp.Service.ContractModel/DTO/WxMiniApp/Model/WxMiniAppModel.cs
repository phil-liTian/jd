using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mallcoo.LiteApp.Service.ContractModel.DTO
{
    public class WxMiniAppModel
    {
        /// <summary>
        /// 小程序名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 小程序Appid
        /// </summary>
        public string AppID { get; set; }

        /// <summary>
        /// 小程序的版本号
        /// </summary>
        public string Version { get; set; }

        /// <summary>
        /// 是否支持模板跳转小程序
        /// </summary>
        public bool? IsCanJump { get; set; }

        /// <summary>
        /// 小程序主键ID
        /// </summary>
        public long MiniId { get; set; }

        /// <summary>
        /// 1、微信小程序 2、支付宝小程序,3:云闪付
        /// </summary>
        public int LiteAppType { get; set; }
    }
}
