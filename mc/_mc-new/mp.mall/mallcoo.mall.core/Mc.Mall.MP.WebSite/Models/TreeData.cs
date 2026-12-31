using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Mallcoo.Lib.Entity
{
    /// <summary>
    /// 临时表
    /// </summary>
    public class TreeData
    {
        public long id { set; get; }
        public long pareId { get; set; }
        public string name { get; set; }
        public bool open { get; set; }
        public bool isParent { get; set; }
        public string Code { get; set; }
    }

}
