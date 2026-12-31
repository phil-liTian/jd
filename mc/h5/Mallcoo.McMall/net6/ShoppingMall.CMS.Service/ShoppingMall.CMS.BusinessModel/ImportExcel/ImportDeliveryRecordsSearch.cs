using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.ImportExcel
{
    public class ImportDeliveryRecordsSearch
    {
        public string OrderNo { get; set; }

        /// <summary>
        /// 集团ID
        /// </summary>
        public long GroupID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        public DateTime? StartTime { get; set; }
        public DateTime? EndTime { get; set; }

        public DeliveryStatus DeliveryStatus { get; set; }

        public int PageIndex { get; set; }
        public int PageSize { get; set; }

        public ImportDeliveryRecordsSearch() {
            PageIndex = 1;
            PageSize = 10;
        }

    }
}
