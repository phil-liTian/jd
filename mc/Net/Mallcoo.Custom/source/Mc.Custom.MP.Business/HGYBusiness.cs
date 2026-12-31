using Mc.Custom.Entity.HGY;
using Mc.Custom.MP.Repository;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public class HGYBusiness
    {
        private static RegisterRewardRepository registerRewardRepository => MongoDB.Repository.RepositoryContainer.Resolve<RegisterRewardRepository>();

        private static RegisterTypeRepository registerTypeRepository => MongoDB.Repository.RepositoryContainer.Resolve<RegisterTypeRepository>();

        public static async Task<Tuple<long, List<RegisterType>>> GetRegisterTypeList(long mallId, Status? status, string name, int pageIndex, int pageSize)
        {
            var filter = RegisterTypeRepository.Filter.Where(e => e.MallID == mallId && e.Status != Mall.Enum.Status.Deleted);
            if (status.HasValue)
            {
                filter = RegisterTypeRepository.Filter.And(filter, RegisterTypeRepository.Filter.Where(e => e.Status == status));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = RegisterTypeRepository.Filter.And(filter, RegisterTypeRepository.Filter.Where(e => e.Name.Contains(name)));
            }
            var count = await registerTypeRepository.CountAsync(filter);
            var list = await registerTypeRepository.GetListAsync(filter, sort: RegisterTypeRepository.Sort.Descending(e => e.Order));
            return new Tuple<long, List<RegisterType>>(count, list);
        }

        public static async Task<Tuple<long, List<RegisterReward>>> RewardConfigList(long mallId, Status? status, string name, long? typeId, int pageIndex, int pageSize)
        {
            var filter = RegisterRewardRepository.Filter.Where(e => e.MallID == mallId && e.Status != Mall.Enum.Status.Deleted);
            if (status.HasValue)
            {
                filter = RegisterRewardRepository.Filter.And(filter, RegisterRewardRepository.Filter.Where(e => e.Status == status));
            }
            if (!string.IsNullOrEmpty(name))
            {
                filter = RegisterRewardRepository.Filter.And(filter, RegisterRewardRepository.Filter.Where(e => e.Name.Contains(name)));
            }
            if (typeId.HasValue)
            {
                filter = RegisterRewardRepository.Filter.And(filter, RegisterRewardRepository.Filter.Where(e => e.TypeID == typeId));
            }
            var count = await registerRewardRepository.CountAsync(filter);
            var list = await registerRewardRepository.GetListAsync(filter, sort: RegisterRewardRepository.Sort.Descending(e => e.Order));
            return new Tuple<long, List<RegisterReward>>(count, list);
        }
    }
}
