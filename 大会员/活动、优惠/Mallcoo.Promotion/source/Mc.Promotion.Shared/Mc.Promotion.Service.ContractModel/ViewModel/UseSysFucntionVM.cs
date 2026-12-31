using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.ViewModel
{
    /// <summary>
    /// 使用系统功能
    /// </summary>
    public class UseSysFucntionVM
    {
        /// <summary>
        /// 系统功能的内容类型：自定义链接或系统功能sysfunc
        /// </summary>
        public CmsType CmsType { get; set; }
        /// <summary>
        /// 自定义链接
        /// </summary>
        public string Url { get; set; }

        /// <summary>
        /// 最终所选的系统功能类型
        /// </summary>
        public SysfuncOptionType OptionType { get; set; }
        /// <summary>
        /// 一级选项
        /// </summary>
        public MSysfunctionList OptionLevel1 { get; set; }
        /// <summary>
        /// 二级选项
        /// </summary>
        public MSysfunctionList? OptionLevel2 { get; set; }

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
        public MJsEvent? JsEvent { get; set; }
    }
}
