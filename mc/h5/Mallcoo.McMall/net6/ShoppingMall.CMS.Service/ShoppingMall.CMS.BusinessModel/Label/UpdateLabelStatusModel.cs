using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class UpdateLabelStatusModel
    {
        public long Id { get; set; }

        public Status Status { get; set; }

        public long MallID { get; set; }

        public long GroupID { get; set; }
    }
}
