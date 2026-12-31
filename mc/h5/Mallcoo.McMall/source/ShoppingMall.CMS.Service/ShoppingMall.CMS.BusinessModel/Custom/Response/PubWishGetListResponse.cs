using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class PubWishGetListResponse
    {

        /// <summary>
        /// 寄存配置集合
        /// </summary>
        public List<PubWishesModel> PubWishes { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount;

        public PubWishGetListResponse()
        {
            TotalCount = 0;
            this.PubWishes = new List<PubWishesModel>();
        }
    }
}
