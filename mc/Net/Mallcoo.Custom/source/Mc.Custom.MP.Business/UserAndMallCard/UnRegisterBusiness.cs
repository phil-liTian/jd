using Mc.Custom.Entity.User;
using Mc.Custom.MP.Repository.User;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business.UserAndMallCard
{
    public class UnRegisterBusiness : BaseBusiness
    {
        public const string UnregisterDESKey = "yFOh;5{? !_ + B0,jb < ~8]$>=f72(Zkx%/";
        static UnRegisterUserRecordRepository unRegisterUserRecordRepository => RepositoryContainer.Resolve<UnRegisterUserRecordRepository>();

        public static async Task UnRegisterUserAndMallCard(UnRegisterUserRecord entity)
        {
            await unRegisterUserRecordRepository.Save(entity);
        }
        public static async Task<UnRegisterUserRecord> GetUnRegisterData(long mallId, string mobile)
        {
            return await unRegisterUserRecordRepository.GetAsync(mallId, mobile);
        }
        public static async Task Delete(UnRegisterUserRecord entity)
        {
            await unRegisterUserRecordRepository.Delete(entity);
        }
        public static async Task<Tuple<List<UnRegisterUserRecord>, long>> GetListAsync(long mallId, int pageIndex, int pageSize)
        {
            return await unRegisterUserRecordRepository.GetListAsync(mallId, pageIndex, pageSize);
        }
    }
}
