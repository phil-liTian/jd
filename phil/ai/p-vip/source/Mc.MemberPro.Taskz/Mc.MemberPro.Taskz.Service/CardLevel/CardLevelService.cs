using Mc.MemberPro.Entity;
using Mc.MemberPro.Taskz.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.MemberPro.Taskz.Service
{
    /// <summary>
    /// 卡等级service
    /// </summary>
    public class CardLevelService
    {
        #region 初始化

        /// <summary>
        /// 卡等级 - 异步仓储
        /// </summary>
        private readonly CardLevelRepositoryAsync CardLevelRepositoryAsync;

        public CardLevelService(CardLevelRepositoryAsync cardLevelRepositoryAsync)
        {
            this.CardLevelRepositoryAsync = cardLevelRepositoryAsync;
        }
        #endregion

        /// <summary>
        /// 获取卡等级名称
        /// </summary>
        /// <returns></returns>
        public async Task<string> GetCardLevelNameByID(long ID)
        {
            return await CardLevelRepositoryAsync.GetCardLevelNameByID(ID);
        }
    }
}
