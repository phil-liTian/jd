using Mc.Mall.Enum;
using Mc.Mall.Service.ContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mc.MemberPro.MP.WebSite.Model
{
    /// <summary>
    /// 轮播图DTO
    /// </summary>
    public class SlideShowModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 打开内容ID
        /// </summary>
        public long SysfunctionResID { get; set; }

        /// <summary>
        /// 描述
        /// </summary>
        public string ResDesc { get; set; }

        /// <summary>
        /// 图片url
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 打开内容
        /// </summary>
        public SysfunctionResModel SysfunctionRes { get; set; }
    }
}