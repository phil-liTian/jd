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
    /// 赞
    /// </summary>
    public class LaudService
    {
        private const string CACHE_KEY_PREFIX = "home:laud";
        
        private readonly LaudRepo laudRepo;
        private readonly ShopRepo shopRepo;
        private readonly MallRedisCacheService mallRedisCacheService;

        public LaudService(LaudRepo laudRepo, ShopRepo shopRepo, MallRedisCacheService mallRedisCacheService)
        {
            this.laudRepo = laudRepo;
            this.shopRepo = shopRepo;
            this.mallRedisCacheService = mallRedisCacheService;
        }


        #region 点赞或取消赞
        /// <summary>
        /// 点赞增加详细信息并更总数量
        /// </summary>
        /// <param name="insertModel"></param>
        /// <param name="isPlus">是否是增加,默认增加(赞还是取消赞)</param>
        /// <returns></returns>
        public async Task<ResponseModel<long>> InsertAsy(LaudModel request, bool isPlus = true)
        {
            ResponseModel<long> result = new ResponseModel<long>();
            if (request == null || request.UID <= 0 || request.RID <= 0 || (int)request.Type <= 0 || request.MID <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            // 增加RedisCache 3秒判断
            if (!await mallRedisCacheService.LockTakeAsync(CACHE_KEY_PREFIX, request.UID, request.MID, request.RID, request.Type))
            {
                result.Message = "您的操作太频繁，请稍后再试。";
                return result;
            }

            if (await laudRepo.IsLaud(request.UID, request.RID,request.MID, request.Type)) {
                return result;
            }
            var insertModel = Transform(request);

            result.Data= await laudRepo.Insert(insertModel, isPlus);

            return result;
        }
        #endregion

        #region 获取是否已经点赞

        /// <summary>
        /// 获取当前用户是否已经点赞
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="type"></param>
        /// <returns></returns>
        public async Task<ResponseModel<GetIsLaudData>> IsLaud(GetIsLaudModel request)
        {
            ResponseModel<GetIsLaudData> result = new ResponseModel<GetIsLaudData>();
            result.Data = new GetIsLaudData();
            if (request == null || request.UID<=0 || request.RID<=0 || (int)request.Type <= 0 || request.MID<=0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }

            bool isLaud = await laudRepo.IsLaud(request.UID, request.RID,request.MID, request.Type);
            //获取该商户的点赞总数
            long count = await shopRepo.GetPraiseSum(request.RID);
            //long count = await laudRepo.GetLaudCount(request.RID, request.MID, request.Type);
            result.Data.IsLaud = isLaud;
            result.Data.LaudCount = count;

            return result;
        }

        #endregion

        #region 转换

        /// <summary>
        /// 转换
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        private Laud Transform(LaudModel request)
        {
            Laud entity = new Laud();
            entity.CreateTime = DateTime.Now; //request.CreateTime;
            entity.ID = request.ID;
            entity.RID = request.RID;
            entity.Type = request.Type;
            entity.UID = request.UID;
            entity.MallID = request.MID;

            return entity;
        }

        #endregion


    }
}
