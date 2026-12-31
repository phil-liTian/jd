using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class ProductLabelActivityRequest
    {
        public long Id { get; set; }

        public string Name { get; set; }

        public long LabelId { get; set; }

        public long LabelPhotoId { get; set; }

        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }

        public List<long> ItemIds { get; set; }
    }
}
