using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ThirdParty.Service.Impl.ShoppingERP.Response
{
    /// <summary>
    /// 预定网格接口数据model
    /// </summary>
    public class ReserveGridModel
    {
        public string DUniqueID { get; set; }

        public List<ReserveGridItem> ReserveGridModelList { get; set; }
    }

    public class ReserveGridItem
    {
        public long GridId { get; set; }
        public string GridNum { get; set; }
        public long ShelfId { get; set; }
        public string ShelfNum { get; set; }
        public long WareHouseId { get; set; }
        public string WareHouseNum { get; set; }
    }
}
