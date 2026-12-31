using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
namespace Mc.MemberPro.MP.Repository
{
    public class RedeemCodeRepoAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCode, long>
    {
        /// <summary>
        /// 获取兑换码生成记录
        /// </summary>
        /// <returns></returns>
        public async Task<RedeemCode> GetOne(long mallID, long redeemCodeID)
        {
            return await GetAsync(x => x.ID == redeemCodeID && x.MallID == mallID);
        }

        /// <summary>
        /// 获取指定条数待过期的兑换码
        /// </summary>
        /// <param name="limit">指定条数</param>
        /// <returns></returns>
        public async Task<List<RedeemCode>> GetListByExpire(int limit)
        {
            return await base.GetListAsync(x => x.ExpireTime <= DateTime.Now && x.CreateDetailStatus == CreateDetailStatus.NotStart, limit: limit);
        }

        /// <summary>
        ///  兑换码自动生成任务完成（状态更新为已完成）
        /// </summary>
        /// <param name="ids">兑换码自动生成任务ID集合</param>
        /// <returns></returns>
        public async Task RedeemCodeGenerateComplete(long redeemCodeID)
        {
            await base.UpdateOneAsync(x => x.ID == redeemCodeID,
                x => x.Set(m => m.CreateDetailStatus, CreateDetailStatus.Completed));
        }
        /// <summary>
        /// 批量更新已经过期的兑换码
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task RedeemCodeExpire(List<long> ids)
        {
            await base.UpdateManyAsync(A => ids.Contains(A.ID),
                S => S.Set(m => m.CreateDetailStatus, CreateDetailStatus.Expired));
        }

        /// <summary>
        /// 根据ID获取兑换码
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task<List<RedeemCode>> GetListByIds(List<long> ids)
        {
            return await base.GetListAsync(x => ids.Contains(x.ID));
        }
    }
}
