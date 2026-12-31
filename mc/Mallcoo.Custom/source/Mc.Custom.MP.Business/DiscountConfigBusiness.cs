using Mc.Custom.Entity.Discount;
using Mc.Custom.MP.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 自定义会员卡等级折扣率配置 配置——云上方舟
    /// 
    /// </summary>
    public class DiscountConfigBusiness
    {
        private static DiscountConfigRepository discountConfigRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<DiscountConfigRepository>(); }
        }


        public static async Task Update(DiscountConfig customMemberRights)
        {
            await discountConfigRepository.UpdateOneAsync(e => e.ID == customMemberRights.ID, customMemberRights);
        }

        public static async Task Insert(DiscountConfig model)
        {
            await discountConfigRepository.InsertAsync(model);
        }


        /// <summary>
        /// 查询 商场卡等级对应折扣信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<DiscountConfig> GetConfig(long mallid)
        {
            var filter = DiscountConfigRepository.Filter.Where(e => e.MallID == mallid);
            //var sort = DiscountConfigRepository.Sort.Descending(e => e.CardLevel);
            return await discountConfigRepository.GetAsync(filter);
        }



        /// <summary>
        /// 查询 商场卡等级对应折扣信息
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        //public static async Task<DiscountConfig> GetCardDiscound(long mallid)
        //{
        //    var config = DiscountConfigRepository.Filter.Where(e => e.MallID == mallid);
        //    var sort = DiscountConfigRepository.Sort.Descending(e => e.CardLevel);
        //    return await discountConfigRepository.GetAsync(filter, sort: sort);
        //}
    }
}
