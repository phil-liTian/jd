using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WuYue.WeChat.Repository;

namespace WuYue.WeChat.Service
{
    public class AppActiveDailyCountService
    {
        private static AppActiveDailyCountRepo appActiveDailyCountRepo => RepositoryContainer.Resolve<AppActiveDailyCountRepo>();
        public static async Task<object> GetTestData()
        {
            return await appActiveDailyCountRepo.GetListAsync(sortExp: o => o.Date, sortType: SortType.Descending, limit: 10);
        }

        //public static async Task 
    }
}
