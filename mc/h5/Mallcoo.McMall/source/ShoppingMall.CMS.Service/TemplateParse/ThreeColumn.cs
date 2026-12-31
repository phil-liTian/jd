using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template;

namespace TemplateParse
{
    /// <summary>
    /// 三列的模板
    /// </summary>
    public class ThreeColumn : CommonProcess, IHtmlParse
    {
        public ThreeColumn()
        {
            this.Name = "ThreeColumn";
        }
    }
}
