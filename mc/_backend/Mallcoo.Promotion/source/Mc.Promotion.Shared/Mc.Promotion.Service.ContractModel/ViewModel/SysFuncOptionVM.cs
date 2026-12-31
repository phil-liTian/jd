using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Service.ContractModel.ViewModel
{
    public class SysFuncOptionVM
    {
        /// <summary>
        /// 轻应用系统功能
        /// </summary>
        public MSysfunctionList MSysfunction { get; set; }
        /// <summary>
        /// 系统功能名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 系统功能Code
        /// </summary>
        public string Code { get; set; }
        /// <summary>
        /// 系统功能类型
        /// </summary>
        public SysfuncOptionType OptionType { get; set; }
        /// <summary>
        /// 系统功能url
        /// </summary>
        public string Url { get; set; }
        /// <summary>
        /// 系统功能类型(Type)为js事件时的具体事件：wxscan|微信扫一扫,scanIntegral|扫码积分，photoIntegral|拍照积分
        /// </summary>
        public MJsEvent? JsEvent { get; set; }
        /// <summary>
        /// 系统功能所属站点
        /// </summary>
        public LappSite Site { get; set; }
        /// <summary>
        /// 下级系统功能列表
        /// </summary>
        public List<SysFuncOptionVM> ChildrenList { get; set; }

    }
}
