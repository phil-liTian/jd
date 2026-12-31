using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.AppStore.Entity.Developer;
using Mc.AppStore.MP.Repository;

namespace Mc.AppStore.MP.Business
{
    public class DeveloperInfoBusiness
    {
        private static readonly DeveloperInfoRepository DeveloperRepo = new DeveloperInfoRepository();

        /// <summary>
        /// 搜索开发者
        /// </summary>
        /// <param name="keyWord"></param>
        /// <returns></returns>
        public static async Task<List<DeveloperInfo>> GetDeveloperList(string keyWord)
        {
            return await DeveloperRepo.QueryDeveloperInfos(keyWord);
        }

    }
}
