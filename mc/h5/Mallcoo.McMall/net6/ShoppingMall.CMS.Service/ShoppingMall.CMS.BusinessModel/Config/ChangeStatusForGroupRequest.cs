using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Config
{
    public class ChangeStatusForGroupRequest
    {

        public long MallID { get; set; }

        public long GroupID { get; set; }

        public long ChannelID { get; set; }
    }
}
