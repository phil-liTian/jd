using Mc.Promotion.BaseRepository;
using Mc.Promotion.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 测试
    /// </summary>
    public class TestRepo : MallSPBaseRepository_Mongo<Test, long>
    {
        /// <summary>
        /// 取数据测试
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<Test> GeyByID(long id)
        {
            var filter = Filter.And(Filter.Eq(nameof(Test.ID), id));
            return await GetAsync(filter);
        }

        /// <summary>
        /// 存数据测试
        /// </summary>
        /// <param name="t"></param>
        /// <returns></returns>
        public async Task Insert(Test t)
        {
            await InsertAsync(t);
        }
    }
}
