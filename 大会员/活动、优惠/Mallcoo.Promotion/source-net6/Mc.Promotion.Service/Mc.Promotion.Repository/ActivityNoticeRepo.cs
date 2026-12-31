using Mc.Promotion.BaseRepository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Promotion.Repository
{
    /// <summary>
    /// 提醒变更
    /// </summary>
    public class ActivityNoticeRepo : MallSPBaseRepository_Mongo<Mall.Entity.ActivityNotice, long>
    {
        #region 查找是否有需要处理的数据
        /// <summary>
        /// 查找是否有需要处理的数据
        /// </summary>
        /// <param name="executeTimeDay">天数戳</param>
        /// <returns></returns>
        public async Task<bool> IsExists(long executeTimeDay)
        {
            //var executeTimeDay = Convert.ToInt64(Math.Floor(DateTime.Now.Subtract(new DateTime(1970, 1, 1)).TotalDays));
            var filter = Filter.And(
                                Filter.Eq(x => x.ExecuteStatus, 1),
                                Filter.Lte(x => x.ExecuteTimeDay, executeTimeDay)
                );
            return await base.ExistsAsync(filter: filter);
        }
        #endregion

        #region 找到一条数据
        /// <summary>
        /// 找到一条待执行的数据
        /// </summary>
        /// <param name="executeTimeDay">天数戳</param>
        /// <returns></returns>
        public async Task<Mall.Entity.ActivityNotice> GetNotice(long executeTimeDay)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ExecuteStatus, 1),
                                Filter.Lte(x => x.ExecuteTimeDay, executeTimeDay)
                );
            var update = Update.Set(x => x.ExecuteStatus,2).Set(x => x.ExecuteTime,DateTime.Now);
            return await base.FindOneAndUpdateAsync(filter: filter, update: update);
        }
        #endregion

        #region 最后一次修改与没修改前一致 则无需处理
        /// <summary>
        /// 最后一次修改与没修改前一致 则无需处理
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task NotExcute(long id,string mess)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.ExecuteStatus, 5).Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion

        #region 失败
        /// <summary>
        /// 失败
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="mess">信息</param>
        /// <returns></returns>
        public async Task FailTask(long id,string mess)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.ExecuteStatus, 4).Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion 
        #region 完成
        /// <summary>
        /// 完成
        /// </summary>
        /// <param name="id">id</param>
        /// <param name="mess">信息</param>
        /// <returns></returns>
        public async Task CompleteTask(long id, string mess)
        {
            var filter = Filter.Eq(x => x.ID, id);
            var update = Update.Set(x => x.ExecuteStatus, 3).Set(x => x.Desc, mess);
            await base.UpdateOneAsync(filter: filter, update: update);
        }
        #endregion 

    }
}
