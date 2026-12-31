using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Customization.Shop.Model
{
    public class GetShopListModel
    {
        /// <summary>
        /// 参数id
        /// </summary>
        public string id { get; set; }
        /// <summary>
        /// 标题
        /// </summary>
        public string title { get; set; }
        /// <summary>
        /// 摘要
        /// </summary>
        public string summary { get; set; }
        /// <summary>
        /// 要素内容1
        /// </summary>
        public string tag { get; set; }
        /// <summary>
        /// 要素内容2
        /// </summary>
        public string label { get; set; }
        /// <summary>
        /// 图片地址
        /// </summary>
        public string thumbnail { get; set; }
        /// <summary>
        /// 跳转地址
        /// </summary>
        public string auchor { get; set; }
        /// <summary>
        /// 自定义参数
        /// </summary>
        public string testId { get; set; }
    }
}
