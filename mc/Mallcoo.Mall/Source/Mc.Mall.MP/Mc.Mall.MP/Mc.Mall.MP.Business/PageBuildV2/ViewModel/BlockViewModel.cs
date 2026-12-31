using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2.ViewModel
{
    public class BlockViewModel: Entity.PageBuild.Block
    {
        public Dictionary<string,string> Styles { get; set; }
        public int _SlideCount { get; set; }
        public string _DirectionClass { get; set; }
        public string _HeightStyle { get; set; }
    }
}
