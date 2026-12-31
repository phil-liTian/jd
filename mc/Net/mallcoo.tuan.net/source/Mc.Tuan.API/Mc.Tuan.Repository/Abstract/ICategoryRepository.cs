using Mc.Tuan.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 团购分类仓储
    /// </summary>
    public interface ICategoryRepository
    {
        /// <summary>
        /// 获取商场团购分类列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        Task<List<Category>> GetCategoryList(long mallID);

        Task<List<Category>> GetByIds(IEnumerable<long> cids);

        /// <summary>
        /// 获取所有的分类
        /// </summary>
        /// <param name="mallIds"></param>
        /// <returns></returns>
        Task<List<Category>> GetAllCategories(List<long> mallIds);
    }
}
