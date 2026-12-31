using System;
using System.Threading.Tasks;
using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;

namespace Mc.ClientUser.Repository
{
    /// <summary>
    /// 签到企微关注记录仓储
    /// </summary>
    public class CheckInWecomRecordRepo : ClientUserConsumeBaseRepository_Mongo<CheckInWecomRecord, long>
    {
        /// <summary>
        /// 是否已关注企微
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <returns></returns>
        public async Task<bool> IsFollowedAsync(long userId, long mallId)
        {
            return await ExistsAsync(x => x.UserID == userId && x.MallID == mallId);
        }

        /// <summary>
        /// 是否已关注企微
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="wecomConfigId">企微配置ID</param>
        /// <returns></returns>
        public async Task<bool> IsFollowedAsync(long userId, long mallId, string wecomConfigId)
        {
            return await ExistsAsync(x => x.UserID == userId && x.MallID == mallId && x.WecomConfigID == wecomConfigId);
        }

        /// <summary>
        /// 创建关注企微记录
        /// </summary>
        /// <param name="userId">用户ID</param>
        /// <param name="mallId">商场ID</param>
        /// <param name="wecomConfigId">企微配置ID</param>
        /// <param name="wecomQrCodeId">企微二维码ID</param>
        /// <returns></returns>
        public async Task CreateAsync(long userId, long mallId, string wecomConfigId, string wecomQrCodeId)
        {
            var model = new CheckInWecomRecord
            {
                UserID = userId,
                MallID = mallId,
                WecomConfigID = wecomConfigId,
                WecomQrCodeID = wecomQrCodeId,
                FollowedTime = DateTime.Now
            };
            await InsertAsync(model, writeConcern: WriteConcern.Acknowledged);
        }
    }
}
