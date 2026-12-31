using Mc.Mall.ClientApp.Repository;
using Mc.Mall.ClientApp.ActivityEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.ClientApp.Service.ContractModel.Activity;
using Mc.Mall.Code;
using Mc.Mall.ClientApp.Service.ContractModel;

namespace Mc.Mall.ClientApp.Service
{
    /// <summary>
    /// 活动
    /// </summary>
    public class ActService
    {
        #region 构造
        private readonly PromotionOrderRepo orderRepo;
        private readonly ActSignRecordRepo actSignRecordRepo;
        private readonly PromotionSessionRedisRepo proSessionRepo_Redis;
        public ActService(PromotionOrderRepo orderRepo, ActSignRecordRepo actSignRecordRepo, PromotionSessionRedisRepo proSessionRepo_Redis)
        {
            this.orderRepo = orderRepo;
            this.actSignRecordRepo = actSignRecordRepo;
            this.proSessionRepo_Redis = proSessionRepo_Redis;
        }
        #endregion

        #region 查询用户是否需要提醒
        /// <summary>
        /// 商场下是否存在用户报名提醒的数据
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<bool> IsExistsSignRecord(long userId, long mallId)
        {
            return await actSignRecordRepo.IsExists(userId, mallId);
        }

        /// <summary>
        /// 增加提醒数据
        /// </summary>
        /// <param name="record">报名提醒记录</param>
        /// <returns></returns>
        public async Task AddSignRecord(ActSignRecord record)
        {
            await actSignRecordRepo.Add(record);
        }

        /// <summary>
        /// 修改提醒状态
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="isRemind">是否提醒</param>
        /// <returns></returns>
        public async Task UpdateSignRecordRemind(long userId, long mallId, bool isRemind)
        {
            await actSignRecordRepo.UpdateRemaind(userId, mallId, isRemind);
        }

        /// <summary>
        /// 是否需要提醒
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<GetRemindResponse> GetIsNeedSignRecordRemind(GetRemindRequest request, long userId)
        {
            var result = new GetRemindResponse();
            
            // 参数验证
            if (request == null || request.MallID <= 0 || userId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(3) - DateTime.Now;
            var userIsExistsKey = $"act_remind_{request.MallID}_{userId}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            // 查询结果
            bool isNeed = await actSignRecordRepo.GetIsNeedRemaind(userId, request.MallID);
            result.Data = isNeed;
            
            return result;
        }
        #endregion

        #region 标记已读
        /// <summary>
        /// 标记提醒已读
        /// </summary>
        /// <param name="request">请求参数</param>
        /// <param name="userId">用户ID</param>
        /// <returns></returns>
        public async Task<ResponseModel> Read(GetRemindRequest request, long userId)
        {
            var result = new ResponseModel();
            
            // 参数验证
            if (request == null || request.MallID <= 0 || userId <= 0)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = CodeEnum.ParamsError.GetDesc();
                return result;
            }
            #region 是否存在
            var isExistsTs = DateTime.Now.AddSeconds(3) - DateTime.Now;
            var userIsExistsKey = $"act_remind_{request.MallID}_{userId}";
            var isUserExists = proSessionRepo_Redis.IsKeyExists(key: userIsExistsKey, value: 1, ts: isExistsTs);
            if (!isUserExists)
            {
                result.Code = CodeEnum.ParamsError.GetValue();
                result.Message = "点击频率限制,请勿重复点击";
                return result;
            }
            #endregion

            // 判断是否有未读的消息
            bool hasUnread = await actSignRecordRepo.GetIsNeedRemaind(userId, request.MallID);
            if (hasUnread)
            {
                // 存在未读消息，标记为已读
                await actSignRecordRepo.UpdateRemaind(userId, request.MallID, false);
            }
            
            return result;
        }
        #endregion

    }
}
