using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetGiftListRequest
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 第几页
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 每页大小
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 定制订单号
        /// </summary>
        public long CustomOrderID { get; set; }


        public GetGiftListRequest()
        {
            this.PageIndex = 1;
            this.PageSize = 10;
        }
    }
}
