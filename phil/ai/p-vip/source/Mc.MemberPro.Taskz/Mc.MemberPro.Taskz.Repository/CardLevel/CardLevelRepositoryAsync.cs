using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Driver;

namespace Mc.MemberPro.Taskz.Repository
{
    /// <summary>
    /// 卡等级 - 异步仓储
    /// </summary>
    public class CardLevelRepositoryAsync : MemberPro_ExtBaseRepositoryAsync_Mongo<CardLevel, long>
    {
        /// <summary>
        /// 获取卡等级名称
        /// </summary>
        /// <param name="ID"></param>
        /// <returns></returns>
        public async Task<string> GetCardLevelNameByID(long ID)
        {
            string cardLevelName = "";

            var res = await GetAsync(A => A.ID == ID, A => new { A.CardLevelName });

            if (res != null)
            {
                cardLevelName = res.CardLevelName;
            }

            return cardLevelName;
        }
    }
}
