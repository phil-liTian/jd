using Mc.PayCenter.Entity;
using Mc.PayCenter.Enum;
using Mc.PayCenter.Util;
using MongoDB.Driver;

namespace Mc.PayCenter.Repository
{
    /// <summary>
    /// 商户进件记录仓储
    /// </summary>
    [DependencyIoc(typeof(ShopApplyRecordRepository))]
    public class ShopApplyRecordRepository : BaseRepositoryAsync<ShopApplyRecord, string>
    {
        /// <summary>
        /// 获取进件记录
        /// </summary>
        /// <param name="mchId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetApplyRecordByAccountId(long mchId)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId);
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 根据商户Id和进件渠道获取进件记录
        /// </summary>
        /// <param name="mchId"></param>
        /// <param name="applyChannels"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetApplyRecordByAccountIdAndChannels(long mchId, ApplyChannelType[] applyChannels)
        {
            var filter = Filter.Where(x => x.ShopAccountId == mchId && applyChannels.Contains(x.ApplyChannel));
            return await GetListAsync(filter);
        }



        public async Task<bool> UpdateChannelApplyRecord(ShopApplyRecord record, bool isUpsert = true)
        {
            return await (UpdateOneAsync(filterExp: x => x.ID == record.ID, record, isUpsert, WriteConcern.Acknowledged)) != null;
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="mallId"></param>
        /// <param name="shopName"></param>
        /// <param name="accountType"></param>
        /// <param name="orgType"></param>
        /// <param name="applyMentStatus"></param>
        /// <param name="mchId"></param>
        /// <param name="platAccountId"></param>
        /// <param name="shopId"></param>
        /// <param name="applyChannel"></param>
        /// <param name="payBusinessStatus"></param>
        /// <param name="shopStatus"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<long>, long>> GetPage(long mallId, string shopName, string accountType, string orgType, string applyMentStatus,
            string mchId, long shopId, string applyChannel, int pageIndex, int pageSize)
        {
            var filter = Filter.Empty;

            if (!string.IsNullOrEmpty(shopName))
                filter = Filter.And(filter,
                     Filter.Where(x => x.Name.Contains(shopName)));

            if (shopId > 0)
                filter = Filter.And(filter,
                    Filter.Where(x => x.ShopId == shopId));

            //账号类型
            if (!string.IsNullOrEmpty(accountType))
            {
                var merchantAccountType = (MerchantAccountType)int.Parse(accountType);
                filter = Filter.And(filter, Filter.Where(x => x.AccountType == merchantAccountType));
            }

            if (!string.IsNullOrEmpty(applyChannel) && (!string.IsNullOrEmpty(orgType) || !string.IsNullOrEmpty(applyMentStatus) || !string.IsNullOrEmpty(mchId)))
            {

                if (!string.IsNullOrEmpty(applyChannel))
                {
                    var applyChannelType = (ApplyChannelType)int.Parse(applyChannel);
                    filter = Filter.And(filter,
                     Filter.Where(x => x.ApplyChannel == applyChannelType));
                    if (!string.IsNullOrEmpty(orgType))
                    {

                        filter = Filter.And(filter,
                       Filter.Where(x => x.OrganizationType == int.Parse(orgType)));
                    }

                    if (!string.IsNullOrEmpty(applyMentStatus))
                        filter = Filter.And(filter,
                            Filter.Where(x => x.ApplyMentStatus == (ApplyMentStatus)int.Parse(applyMentStatus)));
                }
                if (!string.IsNullOrEmpty(mchId))
                    filter = Filter.And(filter,
                        Filter.Where(x => x.ChannelMerchantNum == mchId));
            }

            var sort = Sort.Descending(nameof(ShopApplyRecord.ID));

            var projection = Projection.Include(nameof(ShopApplyRecord.ID))
               .Include(nameof(ShopApplyRecord.ShopAccountId));
            var list = await GetListAsync(filter, projection, sort);
            //去重，获取账号Id
            var dataList = list.Select(it => it.ShopAccountId).Distinct().ToList();
            //排序
            dataList.Sort((x, y) => -x.CompareTo(y));

            var count = dataList.Count();
            List<long> accountIds = new List<long>();
            if (pageIndex > 0 && pageSize > 0)
            {
                accountIds = dataList.Skip((pageIndex - 1) * pageSize).Take(pageSize).ToList();
            }
            else
            {
                accountIds = dataList;
            }
            return new Tuple<List<long>, long>(accountIds, count);
        }

        /// <summary>
        /// 获取多个商户进件记录
        /// </summary>
        /// <param name="mchIds"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetApplyRecoordsByIds(List<long> mchIds)
        {
            var filter = Filter.Where(x => mchIds.Contains(x.ShopAccountId));
            return await GetListAsync(filter);
        }
        /// <summary>
        /// 根据进件渠道和账号类型获取进件记录
        /// </summary>
        /// <param name="applyChannel"></param>
        /// <param name="accountType"></param>
        /// <param name="mallId"></param>
        /// <returns></returns>
        public async Task<List<ShopApplyRecord>> GetRecordByChannelAndType(ApplyChannelType applyChannel, MerchantAccountType accountType, long mallId = 0)
        {
            var filter = Filter.Where(x => x.ApplyChannel == applyChannel && x.AccountType == accountType && x.ApplyMentStatus == ApplyMentStatus.ApplyFinished);
            if (mallId > 0)
            {
                filter = Filter.And(filter,
                   Filter.Where(x => x.MallId == mallId));
            }
            else
            {
                filter = Filter.And(filter,
                 Filter.Where(x => x.MallId <= 0));
            }
            var projection = Projection.Include(nameof(ShopApplyRecord.ChannelMchId))
             .Include(nameof(ShopApplyRecord.ShopAccountId));
            return await GetListAsync(filter);
        }



    }
}
