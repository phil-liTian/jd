using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.BI.Library.Model
{
    /// <summary>
    /// BI数据分析
    /// </summary>
    public class BIResponseModel
    {

        /// <summary>
        /// 列表
        /// </summary>
        public List<Columns> columns { get; set; }

        /// <summary>
        /// 数据
        /// </summary>
        public List<Rows> rows { get; set; }


    }

    public class Columns
    {

        /// <summary>
        /// 
        /// </summary>
        public string alias { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string title { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string fullAlias { get; set; }

    }

    public class Rows
    {

        /// <summary>
        /// 
        /// </summary>
        public string g0 { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public long m0 { get; set; }

  


    }
}
