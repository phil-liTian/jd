using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Tuan.Repository.Abstract
{
    /// <summary>
    /// 集团仓储
    /// </summary>
    public interface IMallProjectRepository
    {
        /// <summary>
        /// 查询集团Id
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        Task<long> GetProjectIdAsync(long mallId);
    }
}
