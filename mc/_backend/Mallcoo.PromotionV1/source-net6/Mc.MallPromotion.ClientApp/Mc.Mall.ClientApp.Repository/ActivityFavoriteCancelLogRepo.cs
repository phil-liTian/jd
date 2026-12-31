using Mc.Mall.ClientApp.ActivityEntity;
using Mc.Mall.ClientApp.BaseRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 取消收藏日志
    /// </summary>
    public class ActivityFavoriteCancelLogRepo : MallSPBaseRepository_Mongo<ActivityFavoriteCancelLog, long>
    {
        #region 新增取消收藏日志
        /// <summary>
        /// 新增取消收藏日志记录
        /// </summary>
        /// <param name="log">取消收藏日志实体</param>
        /// <returns></returns>
        public async Task Add(ActivityFavoriteCancelLog log)
        {
            log.CancelTime = DateTime.Now;
            await base.InsertAsync(log);
        }
        #endregion
    }
}