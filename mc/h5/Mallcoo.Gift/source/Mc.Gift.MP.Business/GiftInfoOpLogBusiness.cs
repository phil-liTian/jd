using Mc.Gift.Entity;
using Mc.Gift.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Gift.MP.Business
{
    public class GiftInfoOpLogBusiness
    {
        private static GiftInfoOpLogRepo giftInfoOpLogRepo = RepositoryContainer.Resolve<GiftInfoOpLogRepo>();

        /// <summary>
        /// 获取列表
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="GID"></param>
        /// <returns></returns>
        public static async Task<List<GiftInfoOpLog>> GetGiftInfoOpLogList(long mallID, long GID)
        {
            return await giftInfoOpLogRepo.GetList(mallID, GID);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task Add(GiftInfoOpLog model)
        {
            await giftInfoOpLogRepo.InsertAsync(model);
        }

        
    }
}
