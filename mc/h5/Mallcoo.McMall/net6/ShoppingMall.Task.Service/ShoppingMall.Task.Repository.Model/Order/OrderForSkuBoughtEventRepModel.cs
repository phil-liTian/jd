using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.Model
{
    /// <summary>
    /// 仓储层 Order表指定字段输出 
    /// </summary>
    public class OrderForSkuBoughtEventRepModel
    {
        public long Id { get; set; }
        public long MallId { get; set; }

        public string OrderNo { get; set; }

        public DateTime? PayTime { get; set; }

        public long ShopId { get; set; }

        public DateTime CreateTime { get; set; }
    }
}
