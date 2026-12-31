using Mc.Mall.SharedRepository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Mc.Mall.GeneralEntity;
using System.Linq.Expressions;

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

        /// <summary>
        /// 获取商场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isUseV1"></param>
        /// <returns></returns>
        public static List<GeneralEntity.Mall> GetMallList(long? mallID)
        {
            Expression<Func<GeneralEntity.Mall, bool>> filterExp = t => t.Status == Enum.Status.Normal;
            if (mallID.HasValue)
            {
                filterExp = t => t.Status == Enum.Status.Normal && t.ID == mallID;
            }
            return MallRepo.GetList(filterExp);
        }


        /// <summary>
        /// 获取商场列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="isUseV1"></param>
        /// <returns></returns>
        public static List<GeneralEntity.Mall> GetSPMallList(long? mallID)
        {
            Expression<Func<GeneralEntity.Mall, bool>> filterExp = t => t.Status == Enum.Status.Normal;
            if (mallID.HasValue && mallID.Value > 0)
            {
                filterExp = t => t.Status == Enum.Status.Normal && t.ID == mallID;
            }
            return MallRepo.GetList(filterExp).FindAll(e => e.ID > 10000);
        }
    }
}
