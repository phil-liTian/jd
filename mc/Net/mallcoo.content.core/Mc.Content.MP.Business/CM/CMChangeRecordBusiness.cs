using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Entity;
using Mc.Content.Entity.CM;
using Mc.Content.Enum.CM;
using Mc.Content.MP.Repository.CM;

namespace Mc.Content.MP.Business.CM
{
    public class CMChangeRecordBusiness
    {
        private static CMChangeRecordRepo cmChangeRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMChangeRecordRepo>();
            }
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<CMChangeRecord>> GetListAsync(long id,long mallID)
        {
            var result = await cmChangeRecordRepo.GetListAsync(id,mallID);

            return result;
        }

        
    }
}
