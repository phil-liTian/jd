using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace Mc.MemberPro.MP.Repository
{
    public class RedeemCodeDetailRepoAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<RedeemCodeDetail, long>
    {
        /// <summary>
        /// 获取指定条数待过期的兑换码
        /// </summary>
        /// <param name="limit">指定条数</param>
        /// <returns></returns>
        public async Task<List<RedeemCodeDetail>> GetListByExpire(int limit)
        {
            return await base.GetListAsync(x => x.ExpireTime <= DateTime.Now && x.RedeemCodeStatus == RedeemCodeStatus.NotRedeem, limit: limit);
        }

        /// <summary>
        /// 批量更新已经过期的兑换码
        /// </summary>
        /// <param name="ids"></param>
        /// <returns></returns>
        public async Task RedeemCodeDetailExpire(List<long> ids)
        {
            await base.UpdateManyAsync(A => ids.Contains(A.ID),
                S => S.Set(m => m.RedeemCodeStatus, RedeemCodeStatus.Expired));
        }

        /// <summary>
        /// 获取状态 = 未兑换，但是没有RedeemCode兑换码的数据
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public async Task<List<RedeemCodeDetail>> GetNullCodeList(int limit)
        {
            return await base.GetListAsync(x => string.IsNullOrEmpty(x.RedeemCode) && x.RedeemCodeStatus == RedeemCodeStatus.NotRedeem, limit: limit);
        }
    }
}
