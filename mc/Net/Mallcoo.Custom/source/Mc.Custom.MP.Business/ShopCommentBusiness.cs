using Mc.Custom.Entity.Discount;
using Mc.Custom.Entity.ShopComment;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 自定义商户评论
    /// 
    /// </summary>
    public class ShopCommentBusiness
    {
        private static ShopCommentRepository shopCommentRepository
        {
            get { return MongoDB.Repository.RepositoryContainer.Resolve<ShopCommentRepository>(); }
        }


        public static async Task Update(ShopComment commentModel)
        {
            await shopCommentRepository.UpdateOneAsync(e => e.ID == commentModel.ID, commentModel);
        }

        public static async Task Insert(ShopComment model)
        {
            await shopCommentRepository.InsertAsync(model);
        }



        /// <summary>
        /// 查询 商户评论
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<ShopComment> GetCommentByID(long mallid, long commentID)
        {
            var filter = ShopCommentRepository.Filter.Where(e => e.MallID == mallid && e.ID == commentID && !e.IsDel);
            return await shopCommentRepository.GetAsync(filter);
        }

        /// <summary>
        /// 查询 商户评论
        /// </summary>
        /// <param name="mallid"></param>
        /// <returns></returns>
        public static async Task<ShopComment> GetCommentByShopID(long mallid, long shopID)
        {
            var filter = ShopCommentRepository.Filter.Where(e => e.MallID == mallid && e.ShopID == shopID && !e.IsDel);
            return await shopCommentRepository.GetAsync(filter);
        }



        public static async Task<Tuple<long, List<ShopComment>>> GetCommentList(long mallID, long? shopID, string shopName, int pageIndex = 1, int pageSize = 10)
        {
            var filter = ShopCommentRepository.Filter.Where(e => e.MallID == mallID && !e.IsDel);

            if (shopID.HasValue)
            {
                filter = ShopCommentRepository.Filter.And(filter, ShopCommentRepository.Filter.Where(e => e.ShopID == shopID.Value));
            }

            if (!string.IsNullOrEmpty(shopName))
            {
                filter = ShopCommentRepository.Filter.And(filter, ShopCommentRepository.Filter.Where(e => e.ShopName.Contains(shopName)));
            }

            var sort = ShopCommentRepository.Sort.Descending(x => x.UpdateTime).Descending(x => x.ID);

            if (pageIndex == 0)
            {
                var allList = await shopCommentRepository.GetListAsync(filter, sort: sort);
                return new Tuple<long, List<ShopComment>>(0, allList);
            }

            var list = await shopCommentRepository.GetListAsync(filter, sort: sort, limit: pageSize, skip: (pageIndex - 1) * pageSize);
            var count = await shopCommentRepository.CountAsync(filter);

            return new Tuple<long, List<ShopComment>>(count, list);
        }




    }
}
