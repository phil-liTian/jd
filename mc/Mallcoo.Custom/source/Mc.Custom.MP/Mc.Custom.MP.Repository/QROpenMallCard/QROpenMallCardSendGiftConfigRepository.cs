using Mallcoo.BzLog.AOP;
using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.QROpenMallCard;
using Mc.Custom.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository.QROpenMallCard
{
    public class QROpenMallCardSendGiftConfigRepository : CustomBaseRepository_Mongo<QROpenMallCardSendGiftConfig, long>
    {
        [BzLogAdviceAsync(
            BzType = 37,
            ConnName = "MongoDB_SP_Mall",
            DBName = "SP_Custom",
            EntityName = "Mc.Custom.Entity.QROpenMallCard.QROpenMallCardSendGiftConfig")]
        public async Task Save(QROpenMallCardSendGiftConfig entity, bool isSaveQRData = false)
        {
            if (entity.ID == 0)
            {
                entity.CreateTime = DateTime.Now;
                await InsertAsync(entity);
            }
            else
            {
                if (isSaveQRData == true)
                {
                    await UpdateOneAsync(o => o.MallID == entity.MallID && o.ID == entity.ID, Update.Set(o => o.QRData, entity.QRData));
                    return;
                }
                entity.UpdateTime = DateTime.Now;
                entity.Updator = entity.Creator;
                entity.UpdatorID = entity.CreatorID;
                await UpdateOneAsync(o => o.MallID == entity.MallID && o.ID == entity.ID,
                    Update
                    .Set(o => o.Name, entity.Name)
                    //.Set(o => o.Num, entity.Num)
                    .Set(o => o.StartTime, entity.StartTime)
                    .Set(o => o.EndTime, entity.EndTime)
                    .Set(o => o.Info, entity.Info)
                    .Set(o => o.BGImage, entity.BGImage)
                    .Set(o => o.IsRewardBonus, entity.IsRewardBonus)
                    .Set(o => o.RewardBonus, entity.RewardBonus)
                    .Set(o => o.IsRewardCoupon, entity.IsRewardCoupon)
                    //.Set(o => o.CouponRuleList, entity.CouponRuleList)
                    .Set(o => o.IsRewardGame, entity.IsRewardGame)
                    .Set(o => o.RewardGameList, entity.RewardGameList)
                    .Set(o => o.Updator, entity.Updator)
                    .Set(o => o.UpdatorID, entity.UpdatorID)
                    .Set(o => o.UpdateTime, entity.UpdateTime)
                    );
            }
        }
        public async Task<List<QROpenMallCardSendGiftConfig>> GetListAsync(long mallId, bool? isSingelQR, BasicStatus? status)
        {
            var filter = Filter.Eq(o => o.MallID, mallId);
            if (isSingelQR.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsSingelQR, isSingelQR.Value));
            }
            if (status.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.Status, status.Value));
            }
            return await GetListAsync(filter);
        }

        public async Task<Tuple<List<QROpenMallCardSendGiftConfig>, long>> GetListAsync(long mallId, bool? isSingelQR, BasicStatus? status, int pageIndex, int pageSize)
        {
            var filter = Filter.Eq(o => o.MallID, mallId);
            if (isSingelQR.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.IsSingelQR, isSingelQR.Value));
            }
            if (status.HasValue == true)
            {
                filter = Filter.And(filter, Filter.Eq(o => o.Status, status.Value));
            }
            return await TupleList(filter, sort: Sort.Descending(o => o.Status).Descending(o => o.ID), pageIndex: pageIndex, pageSize
                : pageSize);
        }
        public async Task ChangeStatus(QROpenMallCardSendGiftConfig entity)
        {
            var filter = Filter.And(Filter.Eq(o => o.MallID, entity.MallID), Filter.Eq(o => o.ID, entity.ID));
            await UpdateOneAsync(filter, Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.Updator, entity.Updator)
                .Set(o => o.UpdatorID, entity.UpdatorID)
                .Set(o => o.UpdateTime, entity.UpdateTime)
                );
        }

    }
}
