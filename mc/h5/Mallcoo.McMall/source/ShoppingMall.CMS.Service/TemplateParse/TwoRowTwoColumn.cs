using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Template;

namespace TemplateParse
{
    /// <summary>
    /// 二行二列
    /// </summary>
    public class TwoRowTwoColumn : CommonProcess, IHtmlParse
    {
        public TwoRowTwoColumn()
        {
            this.Name = "TwoRowTwoColumn";
        }
    }
}
