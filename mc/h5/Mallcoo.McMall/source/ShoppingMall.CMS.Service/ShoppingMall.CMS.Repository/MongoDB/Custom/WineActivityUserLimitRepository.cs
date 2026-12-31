using ShoppingMall.Entity.Custom;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 用户创建酒局次数限制表 仓储
    /// </summary>
    public class WineActivityUserLimitRepository : ShoppingMallCustomBaseRep_Mongo<WineActivityUserLimit, string>
    {
        #region 刷数据专用
        /// <summary>
        /// 批量新增数据
        /// </summary>
        /// <param name="entityList"></param>
        public void AddBatch(List<WineActivityUserLimit> entityList)
        {
            InsertBatch(entityList);
        }

        /// <summary>
        /// 删除所有数据
        /// </summary>
        public void DeleteAll()
        {
            var filter = Filter.Where(x => true);
            DeleteMany(filter);
        }
        #endregion
    }
}
