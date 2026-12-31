using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.ViewModel
{
    public class MultiLevelLinkageViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }

        public List<SubMultiLevelLinkageViewModel> Sub { get; set; }
    }

    public class SubMultiLevelLinkageViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public List<LastMultiLevelLinkageViewModel> Sub { get; set; }
    }

    public class LastMultiLevelLinkageViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
    }
}
