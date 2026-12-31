using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Community
{
    /// <summary>
    /// banner列表
    /// </summary>
    public class BannerModel
    {
        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }
        /// <summary>
        /// 图片
        /// </summary>
        public string Photo { get; set; }
        /// <summary>
        /// 打开内容
        /// </summary>
        public string Link { get; set; }
    }
}
