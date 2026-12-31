using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.Service.ContractModel;
using Mc.Mall.Code;
using Mc.Mall.Entity;
using Mc.Mall.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using StackExchange.Redis;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 收藏
    /// </summary>
    public class FavoriteService
    {
        private const string CACHE_KEY_PREFIX = "home:favorite";
        
        private readonly FavoriteRepo favoriteRepo;
        private readonly MallRedisCacheService mallRedisCacheService;

        public FavoriteService(FavoriteRepo favoriteRepo, MallRedisCacheService mallRedisCacheService)
        {
            this.favoriteRepo = favoriteRepo;
            this.mallRedisCacheService = mallRedisCacheService;
        }

        #region 收藏(动作)

        /// <summary>
        /// 收藏
        /// </summary>
        /// <param name="insertModel"></param>
        /// <param name="isCancel">是否为取消收藏</param>
        /// <returns></returns>
        public async Task<ResponseModel<bool>> InsertAsy(FavouriteRequest request)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (request == null)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            if (request.IsCancel)
            {
                result.Data = true;
                await favoriteRepo.DelFavorite(request.UID, request.RID, request.MID, request.Type);
                result.Data = false;
                return result;
            }

            // 增加RedisCache 3秒判断
            if (!await mallRedisCacheService.LockTakeAsync(CACHE_KEY_PREFIX, request.UID, request.MID, request.RID, request.Type))
            {
                result.Message = "您的操作太频繁，请稍后再试。";
                return result;
            }

            var insertModel = Transform(request);
            result.Data = await favoriteRepo.InsertAsy(insertModel);
            return result;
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
        public async Task<ResponseModel<bool>> IsCollection(GetIsCollectionModel request, long uid)
        {
            ResponseModel<bool> result = new ResponseModel<bool>();
            if (request == null || uid <= 0 || request.RID <= 0 || (int)request.Type <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            
            result.Data=await favoriteRepo.IsCollection(uid ,request.RID,request.MID, request.Type);

            return result;

        }
        #endregion

        #region Request实体转换表实体
        /// <summary>
        /// Request实体转换表实体
        /// </summary>
        /// <param name="insertModel"></param>
        /// <returns></returns>
        private Favorite Transform(FavouriteRequest insertModel)
        {
            Favorite entity = new Favorite();
            entity.ID = insertModel.ID;
            entity.RID = insertModel.RID;
            entity.Type = insertModel.Type;
            entity.UID = insertModel.UID;
            entity.MallID = insertModel.MID;
            entity.CreateTime = DateTime.Now;

            return entity;
        }

        #endregion 
    }
}
