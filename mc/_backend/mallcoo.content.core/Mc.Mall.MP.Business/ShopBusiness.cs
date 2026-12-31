using Mc.Content.Entity;
using Mc.Mall.GeneralEntity;
using Mc.Mall.SharedRepository;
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
        /// 获取商家列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static List<Shop> GeShopList(long mallID,string name,int limit=10, bool isAllStatus = false)
        {
            return ShopRepo.GetSuggestList(mallID, name, isAllStatus: isAllStatus);
        }

        /// <summary>
        /// 获取商家列表
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static List<Shop> GeShopListV2(long mallID,string name,int limit=10, bool isAllStatus = false)
        {
            return ShopRepo.GetSuggestListV2(mallID, name, isAllStatus: isAllStatus);
        }

        /// <summary>
        /// 获取商家数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static long GeShopCount(long mallID)
        {
            return ShopRepo.GetCount(mallID,status:Enum.Status.Normal);
        }
    }
}
