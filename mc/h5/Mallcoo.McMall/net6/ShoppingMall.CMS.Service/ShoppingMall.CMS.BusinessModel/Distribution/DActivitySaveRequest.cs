using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Distribution
{
    public class DActivitySaveRequest
    {
        public DistributionActivity Activity { get; set; }

        public List<DItemModel> Items { get; set; }

        public DActivitySaveRequest()
        {
            Items = new List<DItemModel>();
        }
    }
}
