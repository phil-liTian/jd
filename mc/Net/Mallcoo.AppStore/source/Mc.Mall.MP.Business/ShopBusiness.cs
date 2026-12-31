using Mc.Mall.GeneralEntity;
using Mc.Mall.SharedRepository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Mall.MP.Business
{
    public class ShopBusiness
    {
        private static ShopRepo ShopRepo
        {
            get
            {
                return RepositoryContainer.Resolve<ShopRepo>();
            }
        }

        /// <summary>
        /// 获取礼品列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static List<Shop> GeShopList(long mallID,string name,int limit=10)
        {
            return ShopRepo.GetSuggestList(mallID, name);
        }
    }
}
