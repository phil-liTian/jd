using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.XTD
{
    /// <summary>
    /// 获取组件的返回体
    /// </summary>
    public class XTDComponentsResponse : ResponseModel<List<XTDComponentsModel>>
    {

    }
    /// <summary>
    /// 获取单个组件的返回体
    /// </summary>
    public class XTDComponentItemResponse : ResponseModel<XTDComponentsModel>
    {


    }
    /// <summary>
    /// 
    /// </summary>
    public class XTDComponentsModel
    {
        /// <summary>
        /// 组件Code
        /// </summary>
        public string ComponentCode { get; set; }
        /// <summary>
        /// 组件内容
        /// </summary>

        public string ComponentContent { get; set; }

    }
    /// <summary>
    /// 商户内容
    /// </summary>
    public class ShopComponent
    {
        /// <summary>
        /// 查看更多的链接
        /// </summary>
        public string MoreLink { get; set; }
        /// <summary>
        /// 内容list
        /// </summary>
        public object ContentList { get; set; }
    }
}
