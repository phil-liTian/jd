using ShoppingMall.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel
{
    public class JDProductImportTaskDomain
    {
        /// <summary>
        /// 导入JD商品任务表集合
        /// </summary>
        public List<JDProductImportTask> JDProductImportTasks { get; set; }

        /// <summary>
        /// 总数量，用于分页
        /// </summary>
        public int Count { get; set; }

        public JDProductImportTaskDomain()
        {
            this.JDProductImportTasks = new List<JDProductImportTask>();
        }
    }
}
