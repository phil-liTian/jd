using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Apply;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Repository.XC
{
    /// <summary>
    /// 新城吾悦 报名信息
    /// </summary>
    public class ApplyMessageRepo : CustomBaseRepository_Mongo<ApplyMessage, long>
    {
        /// <summary>
        /// 添加
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public async Task<bool> Add(ApplyMessage entity)
        {
            await base.InsertAsync(entity);
            return true;
        }

        /// <summary>
        /// 获取当天报名信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<ApplyMessage> GetApplyMessage(long mallID, long UserID)
        {

            DateTime applytimeStart = DateTime.Today;
            DateTime applytimeEnd = DateTime.Today.AddDays(1);
            return await base.GetAsync(Filter.Where(x => x.MallID == mallID && x.UserID == UserID && x.CreateTime < applytimeEnd && x.CreateTime >= applytimeStart));
        }

        /// <summary>
        /// 获取最后一条报名信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public async Task<List<ApplyMessage>> GetLastApplyMessage(long mallID, long UserID, long aid, int pageSize = 2)
        {

            var list = await base.GetListAsync(x => x.MallID == mallID && x.UserID == UserID && x.ActivityID == aid.ToString(), null, x => x.CreateTime, MongoDB.Repository.SortType.Descending, pageSize);
            return list;
        }

    }
}
