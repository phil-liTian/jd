using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.ClientApp.Repository
{
    /// <summary>
    /// 兑换码生成记录
    /// </summary>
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
    }
}
