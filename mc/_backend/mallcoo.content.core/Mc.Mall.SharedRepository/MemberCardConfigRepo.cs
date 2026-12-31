using Mc.Content.BaseRepository.Mongo;
using Mc.Mall.GeneralEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.SharedRepository
{
    public class MemberCardConfigRepo
    {
        private MemberCardConfigRepository_Mongo memberCardRepo = new MemberCardConfigRepository_Mongo();
        private SPMemberCardConfigRepository_Mongo spmemberCardRepo = new SPMemberCardConfigRepository_Mongo();

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<MemberCardConfig> GetList(long mallId)
        {
            if (Common.IsSPMall(mallId))
            {
                return spmemberCardRepo.GetList(x => x.MallID == mallId && x.Status==Enum.Status.Normal);
            }
            else
            {
                return memberCardRepo.GetList(x => x.MallID == mallId && x.Status == Enum.Status.Normal);
            }

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public List<GeneralEntity.MemberCardConfig> GetListByIds(IEnumerable<long> ids, long mallId)
        {
            if (Common.IsSPMall(mallId))
            {
                return spmemberCardRepo.GetList(x => ids.Contains(x.ID));
            }
            else
            {
                return memberCardRepo.GetList(x => ids.Contains(x.ID));
            }
        }

        private class MemberCardConfigRepository_Mongo : MallcooBaseRepository_Mongo<GeneralEntity.MemberCardConfig, long>
        {

        }

        private class SPMemberCardConfigRepository_Mongo : ClientUserBaseRepository_Mongo<GeneralEntity.MemberCardConfig, long>
        {

        }
    }
}
