using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using MongoDB.Bson;

namespace Mc.MemberPro.MP.Repository
{
    public class RedeemCodeDetailRepo : MemberPro_ExtBaseRepository_Mongo<RedeemCodeDetail, long>
    {
        /// <summary>
        /// 批量新增兑换码
        /// </summary>
        /// <param name="redeemCodeDetailList"></param>
        /// <returns></returns>
        public void AddBatch(List<RedeemCodeDetail> redeemCodeDetailList)
        {
            //return InsertBatchAsync(redeemCodeDetailList);

            InsertBatch(redeemCodeDetailList);
        }

        public async Task<BulkWriteResult> UpdateBatch(List<RedeemCodeDetail> redeemCodeDetailList, Dictionary<long, string> uniqueCode)
        {
            List<UpdateOneModel<RedeemCodeDetail>> das = new List<UpdateOneModel<RedeemCodeDetail>>();
            for (int i = 0; i < redeemCodeDetailList.Count; i++)
            {
                var filterUpdate = Builders<RedeemCodeDetail>.Filter.Eq(A => A.ID, redeemCodeDetailList[i].ID);
                var update = Builders<RedeemCodeDetail>.Update.Set(A => A.RedeemCode, uniqueCode[redeemCodeDetailList[i].ID]);
                var sd = new UpdateOneModel<RedeemCodeDetail>(filterUpdate, update) { IsUpsert = true };
                das.Add(sd);
            }

            return await GetCollection().BulkWriteAsync(das);
        }

        /// <summary>
        /// 获取兑换码明细总数量
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="keyword"></param>
        /// <param name="enableTime"></param>
        /// <returns></returns>
        public long GetCount(long mallID, long redeemCodeID)
        {
            return Count(A => A.MallID == mallID && A.RedeemCodeID == redeemCodeID);
        }
    }
}
