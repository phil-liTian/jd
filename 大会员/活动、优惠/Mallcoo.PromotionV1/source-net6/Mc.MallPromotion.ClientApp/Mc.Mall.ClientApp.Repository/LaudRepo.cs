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
    /// 点赞
    /// </summary>
    public class LaudRepo : MallSPBaseRepository_Mongo<Laud, long>
    {
        private ShopRepo shopRepo = new ShopRepo();

        #region 点赞

        /// <summary>
        /// 点赞增加详细信息并更总数量
        /// </summary>
        /// <param name="insertModel"></param>
        /// <param name="isPlus">是否是增加,默认增加(赞还是取消赞)</param>
        /// <returns></returns>
        public async Task<long> Insert(Laud insertModel, bool isPlus = true)
        {
            long LaudCount = 0;
            if (isPlus)
            {
                await InsertAsync(insertModel);
            }
            else
            {
                //删除
                await FindOneAndDeleteAsync(x => x.ID == insertModel.ID);
            }
            if (insertModel.ID > 0)
            {
                switch (insertModel.Type)
                {
                    case Enum.LaudType.Shop:
                        if (isPlus)
                        {
                            LaudCount = await shopRepo.ModifyPraiseSum(insertModel.RID, 1);
                        }
                        else
                        {
                            LaudCount = await shopRepo.ModifyPraiseSum(insertModel.RID, -1);
                        }
                        break;
                }
            }

            return LaudCount;
        }

        #endregion

        #region 获取是否已经点赞

        /// <summary>
        /// 获取当前用户是否已经点赞
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="rid">关联ID</param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<bool> IsLaud(long userId, long rid, long mid, LaudType type)
        {
            var returnModel = await GetAsync(x => x.UID == userId && x.RID == rid && x.Type == type && x.MallID == mid);
            if (returnModel != null && returnModel.ID > 0)
            {
                return true;
            }
            else { return false; }
        }

        #endregion

        #region 获取点赞总数

        /// <summary>
        /// 获取点赞总数
        /// </summary>
        /// <param name="rid">关联ID</param>
        /// <param name="type"></param>
        /// <returns></returns>
        public Task<long> GetLaudCount(long rid, long mid, LaudType type)
        {
            return CountAsync(x => x.RID == rid && x.Type == type && x.MallID == mid);
        }

        #endregion

    }
}
