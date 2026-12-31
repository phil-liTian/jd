using ShoppingMall.Entity.JDHK;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.OpenService.Repository.Task
{
    /// <summary>
    /// 京东国际资金出境任务表 仓储
    /// </summary>
    public class JDHKFundOverseaTaskRepository : ShoppingMallBaseRepository_Mongo<JDHKFundOverseaTask, string>
    {
        /// <summary>
        /// 新增一条任务数据
        /// </summary>
        /// <param name="entity"></param>
        public void Add(JDHKFundOverseaTask entity)
        {
            Insert(entity);
        }
    }
}
