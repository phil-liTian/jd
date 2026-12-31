using Mc.Redeem.Entity;
using Mc.Redeem.MP.Repository;
using MongoDB.Repository;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.Redeem.MP.Business
{
    public class RedeemRecordBusiness
    {
        private static RedeemRecordRepo RedeemRecordRepo
        {
            get
            {
                return RepositoryContainer.Resolve<RedeemRecordRepo>();
            }
        }

        public static async Task<List<RedeemRecord>> GetList(long mallID, long? iD, string nickName, string mobile, DateTime? startTime, DateTime? endTime, int pageIndex, int pageSize)
        {
            return await RedeemRecordRepo.GetList(mallID, iD, nickName, mobile, startTime, endTime, pageIndex, pageSize);
        }

        public static async Task<long> GetListCount(long mallID, long? iD, string nickName, string mobile, DateTime? startTime, DateTime? endTime)
        {
            return await RedeemRecordRepo.GetListCount(mallID, iD, nickName, mobile, startTime, endTime);
        }
    }
}
