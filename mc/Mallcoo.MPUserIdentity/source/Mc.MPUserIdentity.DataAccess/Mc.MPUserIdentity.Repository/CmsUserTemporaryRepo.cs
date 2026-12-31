using Mc.MPUserIdentity.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MPUserIdentity.Repository
{
    /// <summary>
    /// 临时表
    /// </summary>
    public class CmsUserTemporaryRepo : BaseRepository_Mongo<CmsUserTemporary, long>
    {
        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="list"></param>
        public void Inser_Batch(List<CmsUserTemporary> list)
        {
            base.InsertBatch(list);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public long GetListCount()
        {
            var filter = Filter.Gt(nameof(CmsUserTemporary.ID), 1);
            return base.Count(filter: filter);
        }
    }
}
