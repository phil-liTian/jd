using ShoppingMall.CMS.BusinessModel.Custom.Dto;
using ShoppingMall.Entity.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Response
{
    public class GetGiftListResponse
    {
        /// <summary>
        /// 转赠集合
        /// </summary>
        public List<GiftRecord> GiftRecords { get; set; }

        /// <summary>
        /// 总条数
        /// </summary>
        public long TotalCount;

        public GetGiftListResponse()
        {
            TotalCount = 0;
            this.GiftRecords = new List<GiftRecord>();
        }
    }
}
