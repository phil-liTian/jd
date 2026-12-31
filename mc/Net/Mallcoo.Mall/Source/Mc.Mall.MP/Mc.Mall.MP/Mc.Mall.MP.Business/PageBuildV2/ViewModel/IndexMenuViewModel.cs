using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2.ViewModel
{
    public class IndexMenuViewModel : Entity.IndexMenu
    {
        public string _ClassCol { get; set; }
        public string _PhotoSrc { get; set; }
    }

    public class MenuItemViewModel: Entity.MenuItem
    {
        public string _PhotoSrc { get; set; }
    }
}
