using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class MallSurveyModel
    {
        /// <summary>
        /// 商场图片
        /// </summary>
        public string MallPhoto { get; set; }

        /// <summary>
        /// 微信小程序base64图片
        /// </summary>
        public string WeAppImageBASE64Data { get; set; }
        
        /// <summary>
        /// 微信URL
        /// </summary>
        public string WeixinUrl { get; set; }

        /// <summary>
        /// 微网站URL
        /// </summary>
        public string WeSiteUrl { get; set; }

        /// <summary>
        /// 维保结束时间
        /// </summary>
        public DateTime? MaintenanceEndTime { get; set; }

    }
}