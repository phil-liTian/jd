using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Shop
{
    public class GetShopListResponse
    {
        public string code { get; set; } = "000000";
        public string msg { get; set; }
        public IEnumerable<GetShopListItemModel> list { get; set; } = new List<GetShopListItemModel>();
    }

    public class GetShopListItemModel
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
        public string anchor { get; set; }
        /// <summary>
        /// 自定义参数
        /// </summary>
        public string testId { get; set; }
    }
}
