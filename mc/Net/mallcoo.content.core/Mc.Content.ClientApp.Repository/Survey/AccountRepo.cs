using Mc.Content.BaseRepository.Mongo;
using Mc.Content.Entity.Survey;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Content.ClientApp.Repository
{
    public class AccountRepo : ContentBaseRepository_Mongo<Account, string>
    {
        /// <summary>
        /// 查找账号
        /// </summary>
        /// <returns></returns>
        public async Task<Account> GetAsync(long mallId)
        {
            var result = await base.GetAsync(Filter.Where(a => a.MallID == mallId));

            return result;
        }

        /// <summary>
        /// 添加账号
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task Add(Account account)
        {
            await base.InsertAsync(account);
        }

        public async Task<bool> IsExist(string userName)
        {
            var count = await base.CountAsync(Filter.Where(a => a.UserName == userName));
            return count == 1;
        }
    }
}
