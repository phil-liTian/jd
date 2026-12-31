using Mc.Mall.ClientApp.BaseRepository;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.ClientApp.Repository
{
    /// <summary>
    /// 收藏
    /// </summary>
    public class FavoriteRepo : MallSPBaseRepository_Mongo<Favorite, long>
    {
        #region 收藏(动作)
        /// <summary>
        /// 收藏
        /// </summary>
        /// <param name="insertModel"></param>
        /// <returns></returns>
        public async Task<bool> InsertAsy(Favorite insertModel)
        {
            var filter = Filter.Eq(nameof(Favorite.MallID), insertModel.MallID) & Filter.Eq(nameof(Favorite.UID), insertModel.UID) & Filter.Eq(nameof(Favorite.RID), insertModel.RID) & Filter.Eq(nameof(Favorite.Type), insertModel.Type);
            //await FindOneAndUpdateAsync(filter, insertModel, true);
            var searchModel = await GetAsync(filter);
            if (searchModel != null && searchModel.ID > 0)
            {
                return false;
            }
            await InsertAsync(insertModel);
            await FindOneAndUpdateAsync(filter, insertModel, true);

            if (insertModel.ID > 0)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        #endregion

        #region 删除数据

        public async Task DelFavorite(long userId, long rid, long mallid, FavoriteType type)
        {
            var filter = Filter.Eq(nameof(Favorite.MallID), mallid) & Filter.Eq(nameof(Favorite.UID), userId) & Filter.Eq(nameof(Favorite.Type), type) & Filter.Eq(nameof(Favorite.RID), rid);

            await DeleteOneAsync(filter);

        }
        #endregion 


        #region 判断是否已经收藏
        /// <summary>
        /// 判断是否已经收藏
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="rid">关联ID</param>
        /// <param name="type">类型</param>
        /// <returns></returns>
        public async Task<bool> IsCollection(long userId, long rid, long mallid, FavoriteType type)
        {
            var returnModel = await GetAsync(x => x.UID == userId && x.RID == rid && x.Type == type && x.MallID == mallid);
            if (returnModel != null && returnModel.UID > 0)
            { return true; }
            else { return false; }
        }

        #endregion

        #region 列表
        /// <summary>
        /// 收藏列表
        /// </summary>
        /// <param name="userID"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<List<Favorite>> GetList(long mallID, long? userID = 0, FavoriteType type = FavoriteType.Shop)
        {
            return await GetListAsync(x => x.UID == userID && x.Type == type);
        }
        #endregion
    }
}
