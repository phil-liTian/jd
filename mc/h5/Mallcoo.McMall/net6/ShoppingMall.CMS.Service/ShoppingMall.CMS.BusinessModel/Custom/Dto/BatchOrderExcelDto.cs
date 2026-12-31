using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 批量下单 excel 导入实体
    /// </summary>
    public class BatchOrderExcelDto
    {
        /// <summary>
        /// 酒体
        /// </summary>
        public string WineBody { get; set; }

        /// <summary>
        /// 风味
        /// </summary>
        public string Relish { get; set; }

        /// <summary>
        /// 酒标logo
        /// </summary>
        public string WineLabel { get; set; }

        /// <summary>
        /// 酒标背景
        /// </summary>
        public string WineLabelBack { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public int Qty { get; set; }

        /// <summary>
        /// 寄语标题
        /// </summary>
        public string WishTitle { get; set; }   

        /// <summary>
        /// 寄语标题字体
        /// </summary>
        public string WTFont { get; set; }

        /// <summary>
        /// 寄语内容
        /// </summary>
        public string WishContent { get; set; }


        /// <summary>
        /// 寄语内容字体
        /// </summary>
        public string WCFont { get; set; }

        /// <summary>
        /// 收件人
        /// </summary>
        public string Recipient { get; set; }

        /// <summary>
        /// 收件人手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 省
        /// </summary>
        public string Provice { get; set; }

        /// <summary>
        /// 市
        /// </summary>
        public string City { get; set; }

        /// <summary>
        /// 区
        /// </summary>
        public string Area { get; set; }

        /// <summary>
        /// 详细地址
        /// </summary>
        public string Address { get; set; }
    }
}
