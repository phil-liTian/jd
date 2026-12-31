using Mc.Content.Entity;
using Mc.Mall.SharedRepository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public class MallBusiness
    {
        private static MallRepo MallRepo
        {
            get
            {
                return RepositoryContainer.Resolve<MallRepo>();
            }
        }

        /// <summary>
        /// 获取商场
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static GeneralEntity.Mall GetMall(long mallID)
        {
            return MallRepo.Get(mallID);
        }
    }
}
