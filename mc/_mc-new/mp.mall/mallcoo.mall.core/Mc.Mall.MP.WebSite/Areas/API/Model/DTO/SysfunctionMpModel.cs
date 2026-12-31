using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using Mc.Mall.Entity;
using Mc.Mall.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class SysfunctionMpModel
    {
        /// <summary>
        /// 系统功能资源ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        ///系统功能的内容类型：自定义链接或系统功能sysfunc
        /// </summary>
        public Enum.CmsType CmsType { get; set; }

        /// <summary>
        ///自定义链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 最终所选的系统功能类型
        /// </summary>
        public Enum.SysfuncOptionType OptionType { get; set; }

        /// <summary>
        /// 系统功能类型名称
        /// </summary>
        public string OptionTypeName { get; set; }

        /// <summary>
        /// 一级选项
        /// </summary>        
        public Enum.MSysfunctionList? OptionLevel1 { get; set; }

        /// <summary>
        /// 一级选项名称
        /// </summary>
        public string OptionLevel1Name { get; set; }

        /// <summary>
        /// 二级选项
        /// </summary>
        public Enum.MSysfunctionList? OptionLevel2 { get; set; }

        /// <summary>
        /// 二级选项名称
        /// </summary>
        public string OptionLevel2Name { get; set; }

        /// <summary>
        /// 自定义分类ID(一级)
        /// </summary>
        public long? CategoryID { get; set; }

        /// <summary>
        /// 自定义分类ID(二级)
        /// </summary>
        public long? SubCategoryID { get; set; }

        /// <summary>
        /// 详情ID
        /// </summary>
        public long? RefID { get; set; }

        /// <summary>
        /// 详情名称
        /// </summary>
        public string RefName { get; set; }

        /// <summary>
        /// 系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
        /// </summary>
        public Enum.MJsEvent? JsEvent { get; set; }

        /// <summary>
        /// 小程序，仅当CmsType==Miniprogram时有效
        /// </summary>
        public SysfunctionResMiniprogram Miniprogram { get; set; }


    }
}