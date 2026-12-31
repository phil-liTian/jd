using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Request
{
    /// <summary>
    /// 获取私定二维码活动列表
    /// </summary>
    public class QRCodeActivityRequest:PageBase
    {

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 活动规则名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 批次号
        /// </summary>
        public string BatchNum { get; set; }

        /// <summary>
        /// 是否上线
        /// </summary>
        public bool? IsOnline { get; set; }

        /// <summary>
        /// 构造
        /// </summary>
        public QRCodeActivityRequest() { 
        
        }
    }
}
