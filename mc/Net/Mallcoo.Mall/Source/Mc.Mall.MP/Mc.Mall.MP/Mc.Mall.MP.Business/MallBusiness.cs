using Mc.Mall.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public static class MallBusiness
    {
        private static MallRepo mallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }
        private static MaintenanceRepo maintenanceRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MaintenanceRepo>();
            }
        }
        public static async Task<List<Mc.Mall.Entity.Mall>> GetMallList()
        {
           var list= await mallRepo.GetListAsync(t => t.Status == Mc.Mall.Enum.Status.Normal, includeFieldExp: s => new { s.ID, s.Name }, sortExp: t => t.ID, sortType: MongoDB.Repository.SortType.Ascending);
           return list;
        }

        /// <summary>
        /// 根据商场ID集合查询商场列表
        /// </summary>
        /// <param name="idList">商场ID</param>
        /// <returns></returns>
        public static async Task<List<Mc.Mall.Entity.Mall>> GetMallListByIDList(List<long> idList)
        {
            return await mallRepo.GetListAsync(x => idList.Contains(x.ID) && x.MallType == 1, includeFieldExp: s => new { s.ID });
        }

        /// <summary>
        /// 删除商场
        /// </summary>
        /// <param name="mid"></param>
        /// <param name="updatorID"></param>
        /// <param name="updator"></param>
        /// <returns></returns>
        public static async Task<bool> DeleteMall(long mid, long updatorID, string updator)
        {
            var res = await mallRepo.DeleteMall(mid, updatorID, updator);
            //删除维保
            await maintenanceRepo.FindOneAndDeleteAsync(t => t.MallID == mid);

            return res;
        }

    }
}
