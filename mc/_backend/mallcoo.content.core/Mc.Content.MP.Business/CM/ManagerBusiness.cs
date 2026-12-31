using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Content.Entity;
using Mc.Content.Entity.CM;
using Mc.Content.MP.Repository.CM;

namespace Mc.Content.MP.Business.CM
{
    public class ManagerBusiness
    {
        private static CMManagerRepo ManagerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMManagerRepo>();
            }
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<CMManager>> GetListAsync(long mallId,int pageIndex = 1, int pageSize = 10)
        {
            var result = await ManagerRepo.GetListAsync(mallId,pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long mallId)
        {
            var result = await ManagerRepo.GetCountAsync(mallId);
            return result;
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateCMManagerAsync(CMManager entity)
        {
            return await ManagerRepo.ModifyCMManager(entity);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static async Task<bool> InsertCMManagerAsync(CMManager entity)
        {
            return await ManagerRepo.InsertCMManagerAsync(entity);
        }

        /// <summary>
        /// 删除/冻结
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateStatusAsync(long id,long status, int type, long updateId, string updateName)
        {
            return await ManagerRepo.UpdateStatus(id, status, type, updateId, updateName);
        }
    }
}
