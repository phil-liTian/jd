using Mc.Mall.GeneralEntity;
using Mc.Mall.MP.Repository;
using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public class MemberCardConfigBusiness
    {
        private static MemberCardConfigRepo MemberCardConfigRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MemberCardConfigRepo>();
            }
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static List<MemberCardConfig> GetMemberCardConfigList(long mallID)
        {
            return MemberCardConfigRepo.GetList(mallID);
        }
    }
}
