using Mc.MemberPro.BaseRepository;
using Mc.MemberPro.Entity;
using Mc.MemberPro.Enum;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Mc.MemberPro.MP.Repository
{
    public class MemberPlusRepo : MemberPro_ExtBaseRepositoryAsync_Mongo<MemberPlus, long>
    {
        /// <summary>
        /// 获取订单列表
        /// </summary>
        /// <returns></returns>
        public Task<List<MemberPlus>> GetList(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startFirstBuyTime, DateTime? endFirstBuyTime, MemberPlusStatus? memberProStatus, int? status,
            DateTime? startEnableTime, DateTime? endEnableTime,
            long cardLevelID, string sf = "_id", string sd = "desc", int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetListFilter(mallID, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime, endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID);

            SortDefinition<MemberPlus> sort = null;
            sort = sd == "desc" ? Sort.Descending(t => t.ID) : Sort.Ascending(t => t.ID);
            int limit = pageSize;
            int skip = (pageIndex - 1) * pageSize;
            return GetListAsync(filter, sort: sort, limit: limit, skip: skip);
        }
        public Task<long> GetCount(long mallID, string cardNo, string mobile, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime, DateTime? startFirstBuyTime, DateTime? endFirstBuyTime
            , MemberPlusStatus? memberProStatus, int? status, DateTime? startEnableTime, DateTime? endEnableTime, long cardLevelID)
        {
            var filter = GetListFilter(mallID, userID, keyword, startExpireTime, endExpireTime, startFirstBuyTime, endFirstBuyTime, memberProStatus, status, startEnableTime, endEnableTime, cardLevelID);
            return CountAsync(filter);
        }

        FilterDefinition<MemberPlus> GetListFilter(long mallID, string userID, string keyword, DateTime? startExpireTime, DateTime? endExpireTime
            , DateTime? startFirstBuyTime, DateTime? endFirstBuyTime, MemberPlusStatus? memberProStatus, int? status, DateTime? startEnableTime, DateTime? endEnableTime, long cardLevelID)
        {
            var filterList = new List<FilterDefinition<MemberPlus>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallID));

            #region 状态逻辑
            filterList.Add(Filter.Eq(x => x.Del, false));
            if (status.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Status, status.Value));
            }
            //指定已冻结时，生效状态任意，不指定已冻结才查生效状态
            if (!(status.HasValue && status.Value == 0) && memberProStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MemberPlusStatus, memberProStatus.Value));
            }
            #endregion

            //前面单独换UserID来查
            //if (!string.IsNullOrEmpty(cardNo))
            //{
            //    filterList.Add(Filter.Eq(x => x.CardNo, cardNo));
            //}
            if (!string.IsNullOrEmpty(userID))
            {
                int ID = 0;

                int.TryParse(userID, out ID);

                filterList.Add(Filter.Eq(x => x.UserID, ID));
            }
            if (!string.IsNullOrEmpty(keyword))
            {
                //前面单独换UserID来查
                //filterList.Add(Filter.Or(Filter.Eq(x => x.RealName, keyword), Filter.Eq(x => x.Mobile, keyword), Filter.Eq(x => x.IDNumber, keyword)));
                filterList.Add(Filter.Or(Filter.Eq(x => x.RealName, keyword), Filter.Eq(x => x.IDNumber, keyword)));
            }

            if (startExpireTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.ExpireTime, startExpireTime.Value));
            }
            if (endExpireTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.ExpireTime, endExpireTime.Value));
            }

            if (startFirstBuyTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.FirstBuyTime, startFirstBuyTime.Value));
            }
            if (endFirstBuyTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.FirstBuyTime, endFirstBuyTime.Value));
            }

            #region 有效时间
            if (startEnableTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.EnableTime, startEnableTime.Value));
            }
            if (endEnableTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.EnableTime, endEnableTime.Value));
            }
            #endregion

            //卡级ID
            if (cardLevelID > 0 || cardLevelID == -1)
            {
                filterList.Add(Filter.Where(x => x.CardLevelID == cardLevelID));
            }



            return Filter.And(filterList);
        }


        /// <summary>
        /// 根据用户关键信息，获取对应UID
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="cardNo"></param>
        /// <param name="keyword"></param>
        /// <returns></returns>
        public async Task<long> GetUserIDByKeyword(long mallID, string cardNo, string keyword)
        {
            //是专门查UID的，所以不加状态和删除判断
            var filter = Filter.Where(x => x.MallID == mallID);
            if (!string.IsNullOrWhiteSpace(cardNo))
            {
                filter &= Filter.Where(x => x.CardNo == cardNo);
            }
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                filter &= Filter.Where(x => x.NickName == keyword || x.Mobile == keyword || x.IDNumber == keyword);
            }

            var projection = Projection.Include(x => x.UserID);

            MemberPlus member = await GetAsync(filter, projection);
            return member != null ? member.UserID : -1;
        }

        /// <summary>
        /// 获取指定用户的付费会员信息
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="userID">用户ID</param>
        /// <returns></returns>
        public async Task<MemberPlus> GetByUser(long mallID, long userID)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID == userID && !x.Del);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 获取指定ID对应的付费会员信息
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public async Task<MemberPlus> GetByID(long mallID, long id)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.ID == id && !x.Del);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 实名认证信息是否被其它用户绑定
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="realName"></param>
        /// <param name="idNumber"></param>
        /// <returns>true：被其它用户绑定，false：未被其它用户绑定</returns>
        public async Task<bool> ExistBindForOtherIdCard(long mallID, long userID, string realName, string idNumber)
        {
            var filter = Filter.Where(x => x.MallID == mallID && x.UserID != userID && x.RealName == realName && x.IDNumber == idNumber);

            return await ExistsAsync(filter);
        }


        /// <summary>
        /// 修改指定付费会员的实名认证信息
        /// </summary>
        /// <param name="id"></param>
        /// <param name="realName"></param>
        /// <param name="idNumber"></param>
        /// <param name="updateID"></param>
        /// <param name="updateName"></param>
        /// <returns></returns>
        public async Task UpdateIdCard(long id, string realName, string idNumber, long updateID, string updateName)
        {
            var filter = Filter.Where(x => x.ID == id);
            var update = Update.Set(x => x.RealName, realName).Set(x => x.IDNumber, idNumber)
                .Set(x => x.UpdatorID, updateID).Set(x => x.Updator, updateName).Set(x => x.UpdateTime, DateTime.Now);

            await UpdateOneAsync(filter, update);
        }
    }
}
