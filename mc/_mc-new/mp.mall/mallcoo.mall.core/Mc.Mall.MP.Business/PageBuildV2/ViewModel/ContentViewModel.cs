using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2.ViewModel
{
    /// <summary>
    /// 用于生成页面Json
    /// </summary>
    public class ContentViewModel : Entity.PageBuild.Content
    {
        public string photoSrc { get; set; }
        public string TimeRegion { get; set; }
        public int _Width { get; set; }
        public int _Height { get; set; }
        public string divStyle { get; set; }
    }
}
