using Mc.Gift.Entity;
using Mc.Gift.Repository;
using MongoDB.Bson.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Gift.Enum;

namespace Mc.Gift.MP.Business
{
    public class GiftExchangeRecordBussiness
    {
        private static GiftExchangeRecordRepo GiftExchangeRecordRepo = new GiftExchangeRecordRepo();

        /// <summary>
        /// 获取礼品兑换记录
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<List<GiftExchangeRecord>> GetGiftInfoList(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderRecordStatus? status, GiftType? giftType, string sortBy, string sortDirection, int pageIndex = 1, int pageSize = 10)
        {
            return await GiftExchangeRecordRepo.GetList(mallID, GID, keyWord, startTime, endTime, status, giftType, sortBy, sortDirection, pageIndex, pageSize);
        }

        /// <summary>
        /// 获取礼品兑换记录数量
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static async Task<long> GetGiftInfoListCount(long mallID, long? GID, DateTime? startTime, DateTime? endTime, string keyWord, OrderRecordStatus? status, GiftType? giftType)
        {
            return await GiftExchangeRecordRepo.GetListCount(mallID, GID, keyWord, startTime, endTime, status, giftType);
        }


        /// <summary>
        /// 获取用户成功兑换的个数
        /// </summary>
        /// <param name="mallid"></param>
        /// <param name="uid"></param>
        /// <param name="gid"></param>
        /// <returns></returns>
        public static async Task<long> GetUserExchangedCount(long mallid,long uid,long gid)
        {
           return await GiftExchangeRecordRepo.GetListCount(mallid, uid, gid);
        }

        /// <summary>
        /// 查询兑换记录
        /// </summary>
        /// <param name="rid"></param>
        /// <returns></returns>
        public static async Task<GiftExchangeRecord> GetRecord(long rid)
        {
            return await GiftExchangeRecordRepo.GetModel(rid);
        }

        public static async Task UpdateRecord(GiftExchangeRecord record)
        {
            await GiftExchangeRecordRepo.UpdateRecord(record);
        }
    }
}
