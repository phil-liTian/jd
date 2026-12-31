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
    public class CMMessageBusiness
    {
        private static CMMessageRepo cmMessageRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMMessageRepo>();
            }
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<CMMessage>> GetListAsync(long ID,long mallID,  long? ManagerID, string Mobile, long? UserID, long? MallCardNo,
            DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = await cmMessageRepo.GetListAsync(ID,mallID, ManagerID,Mobile, UserID, MallCardNo , StartTime, EndTime,pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long ID,long mallID, long? ManagerID, string Mobile, long? UserID, long? MallCardNo,
            DateTime? StartTime, DateTime? EndTime)
        {
            var result = await cmMessageRepo.GetCountAsync(ID,mallID, ManagerID, Mobile, UserID, MallCardNo, StartTime, EndTime);
            return result;
        }

    }
}
