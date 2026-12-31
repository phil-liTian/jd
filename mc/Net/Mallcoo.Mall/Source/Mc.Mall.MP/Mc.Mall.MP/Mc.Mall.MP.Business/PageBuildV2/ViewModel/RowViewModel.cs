using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business.PageBuildV2.ViewModel
{
    public class RowViewModel: Entity.PageBuild.Row
    {
        public bool IsFull { get; set; }
        public bool inMP { get; set; }
        public string textFloatClass { get; set; }
        public string ClassEx { get; set; }
        public string WholeStyle { get; set; }
        /// <summary>
        /// 标题block列表
        /// </summary>
        public List<Entity.PageBuild.Block> TitleBlocks { get; set; }
        public List<Entity.PageBuild.Block> DyBlocks { get; set; }
        public List<Entity.PageBuild.Block> VDyBlocks { get; set; }
        public List<Entity.PageBuild.Block> VDyTitleBlocks { get; set; }
        
    }
}
