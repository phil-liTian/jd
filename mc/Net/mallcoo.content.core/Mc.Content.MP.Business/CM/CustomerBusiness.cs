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
    public class  CustomerBusiness
    {
        private static CMCustomerRepo cmCustomerRepo
        {
            get
            {
                return RepositoryContainer.Resolve<CMCustomerRepo>();
            }
        }

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public static async Task<IEnumerable<CMCustomer>> GetListAsync(long ID,long mallID,  long? CmsUserID, string Mobile, long? UserID, long? MallCardNo, AssignStatus? Status,
            DateTime? StartTime, DateTime? EndTime, int pageIndex = 1, int pageSize = 10)
        {
            var result = await cmCustomerRepo.GetListAsync(ID,mallID, CmsUserID, Mobile, UserID, MallCardNo , Status, StartTime, EndTime,pageIndex, pageSize);

            return result;
        }

        /// <summary>
        /// 获取数量
        /// </summary>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public static async Task<long> GetCountAsync(long ID, long mallID, long? CmsUserID, string Mobile, long? UserID, long? MallCardNo, AssignStatus? Status,
            DateTime? StartTime, DateTime? EndTime)
        {
            var result = await cmCustomerRepo.GetCountAsync(ID,mallID, CmsUserID, Mobile, UserID, MallCardNo, Status, StartTime, EndTime);
            return result;
        }



        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static async Task<long> InsertCMCustomerAsync(CMCustomer entity)
        {
            return await cmCustomerRepo.InsertCMCustomerAsync(entity);
        }

        /// <summary>
        /// 更新
        /// </summary>
        /// <param name="entity"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateCMCustomerAsync(CMCustomer entity)
        {
            return await cmCustomerRepo.ModifyCMCustomer(entity);
        }

        /// <summary>
        /// 删除/冻结
        /// </summary>
        /// <param name="id"></param>
        /// <param name="type"></param>
        /// <param name="updateId"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public static async Task<bool> UpdateStatusAsync(long id, int type, long updateId, string updateName)
        {
            return await cmCustomerRepo.UpdateStatus(id, type, updateId, updateName);
        }
    }
}
