using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ShoppingMall.CMS.WebSite.App_Start
{
    /// <summary>
    /// 默认视图引擎
    /// </summary>
    public class Engine : RazorViewEngine
    {
        /// <summary>
        /// 构造函数
        /// </summary>
        public Engine()
        {
            base.AreaViewLocationFormats = new string[]
            {
                "~/Areas/{2}/Views/PCL/{1}/{0}.cshtml",
                "~/Areas/{2}/Views/Shared/{0}.cshtml",
            };

            base.AreaMasterLocationFormats = new string[]
            {
                "~/Areas/{2}/Views/PCL/{1}/{0}.cshtml",
                "~/Areas/{2}/Views/Shared/{0}.cshtml",
            };

            base.AreaPartialViewLocationFormats = new string[]
            {
                "~/Areas/{2}/Views/PCL/{1}/{0}.cshtml",
                "~/Areas/{2}/Views/Shared/{0}.cshtml",
            };
            base.ViewLocationFormats = new string[]
            {
                "~/Views/{1}/{0}.cshtml",
                "~/Views/PCL/{1}/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
            };

            base.MasterLocationFormats = new string[]
            {
                "~/Views/PCL/{1}/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
            };

            base.PartialViewLocationFormats = new string[]
            {
                "~/Views/PCL/{1}/{0}.cshtml",
                "~/Views/Shared/{0}.cshtml",
            };

            base.FileExtensions = new string[]
            {
                "cshtml",
            };
        }
    }
}