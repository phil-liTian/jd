using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Mallcoo.LiteApp.MP.Models
{
    public class AnalysisConfigModel
    {
        public List<AnalysisConfigEnity> Params { get; set; }
    }

    public class AnalysisConfigEnity
    {
        /// <summary>
        /// 值字段
        /// </summary>
        public string TextField { get; set; }

        /// <summary>
        /// 描述字段
        /// </summary>
        public string DescField { get; set; }

        /// <summary>
        /// 类型字段，1是字符串，2是bool
        /// </summary>
        public int TypeFiled { get; set; }
    }
}