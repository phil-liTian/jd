using Mc.Custom.Entity.YDYun;
using Mc.Custom.Enum;
using Mc.Custom.MP.Repository;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Mall.Enum;
using Mc.Custom.Entity;
using MongoDB.Repository;
using Mc.Custom.Entity.BirthdayGift;
using Mc.Custom.Entity.DYC;
using System.Linq.Expressions;

namespace Mc.Custom.MP.Business
{
    /// <summary>
    /// 券投放
    /// </summary>
    public class BirthdayGiftBusiness
    {


        private static BirthdayGiftRepositoty bgRepository => RepositoryContainer.Resolve<BirthdayGiftRepositoty>();
        private static BirthdayGiftGroupRepositoty groupRepository => RepositoryContainer.Resolve<BirthdayGiftGroupRepositoty>();

        private static BirthdayGiftRecordRepositoty recordRepository => RepositoryContainer.Resolve<BirthdayGiftRecordRepositoty>();

        private static AutoIncrementedRepository autoIncrementedRepository => RepositoryContainer.Resolve<AutoIncrementedRepository>();

        #region 投放券相关
        /// <summary>
        /// 生成券编号
        /// </summary>
        /// <param name="mallID"></param>
        /// <returns></returns>
        public static async Task<string> GenerateCouponNo(long mallID)
        {
            return await autoIncrementedRepository.GetSerialNumberWidthMallID("BirthdayGiftCoupon", "CouponNo", mallID);
        }
        //投放规则 列表ID
        public static async Task<BirthdayGiftCoupon> GetBirthdayGiftCouponById(long id)
        {
            return await bgRepository.GetAsync(e => e.ID == id && !e.IsDel);
        }
        //券ID 渠道
        public static async Task<BirthdayGiftCoupon> GetBirthdayGiftCouponByRuleId(long mallId, long ruleID, long couponChannel)
        {
            return await bgRepository.GetAsync(e => e.RuleID == ruleID && e.MallID == mallId && e.CouponChannel == couponChannel && !e.IsDel);
        }

        public static async Task Update(BirthdayGiftCoupon model)
        {
            await bgRepository.FindOneAndUpdateAsync(e => e.ID == model.ID, model);
        }

        public static async Task Insert(BirthdayGiftCoupon model)
        {
            await bgRepository.InsertAsync(model);
        }
        /// <summary>
        /// 批量插入
        /// </summary>
        /// <param name="models"></param>
        /// <returns></returns>
        public static async Task InsertBatch(List<BirthdayGiftCoupon> models)
        {
            await bgRepository.InsertBatchAsync(models);
        }

        /// <summary>
        /// 批量更新
        /// </summary>
        /// <param name="models"></param>
        /// <returns></returns>
        public static async Task UpdateMany(List<BirthdayGiftCoupon> models)
        {
            foreach (BirthdayGiftCoupon updatePutIn in models)
            {
                await bgRepository.FindOneAndUpdateAsync(BirthdayGiftRepositoty.Filter.Where(o => o.MallID == updatePutIn.MallID && o.ID == updatePutIn.ID), updatePutIn);
            }

        }

        public static async Task<List<BirthdayGiftCoupon>> GetAllList(long mallId, long? couponChannel)
        {
            var filter = BirthdayGiftRepositoty.Filter.Where(e => e.MallID == mallId);
            if (couponChannel.HasValue)
            {
                filter = BirthdayGiftRepositoty.Filter.And(filter, BirthdayGiftRepositoty.Filter.Where(e => e.CouponChannel == couponChannel));
            }
            var list = await bgRepository.GetListAsync(filter, sort: BirthdayGiftRepositoty.Sort.Descending(e => e.ID).Descending(e => e.UpdateTime));
            return new List<BirthdayGiftCoupon>(list);
        }


        public static async Task<Tuple<long, List<BirthdayGiftCoupon>>> GetBirthdayGiftCouponList(long mallId, long? couponChannel, long? groupID, string name, int pageIndex = 0, int pageSize = 10)
        {
            var filter = BirthdayGiftRepositoty.Filter.Where(e => e.MallID == mallId && !e.IsDel);
            if (!string.IsNullOrEmpty(name))
            {
                filter = BirthdayGiftRepositoty.Filter.And(filter, BirthdayGiftRepositoty.Filter.Where(e => e.Name.Contains(name)));
            }
            if (couponChannel.HasValue)
            {
                filter = BirthdayGiftRepositoty.Filter.And(filter, BirthdayGiftRepositoty.Filter.Where(e => e.CouponChannel == couponChannel));
            }
            if (groupID.HasValue)
            {
                //filter = BirthdayGiftRepositoty.Filter.And(filter, BirthdayGiftRepositoty.Filter.Where(e => e.CouponGroupID == groupID));
            }
            if (pageIndex == 0)
            {
                var allList = await bgRepository.GetListAsync(filter, sort: BirthdayGiftRepositoty.Sort.Descending(e => e.ID).Descending(e => e.UpdateTime));
                return new Tuple<long, List<BirthdayGiftCoupon>>(0, allList);
            }
            var count = await bgRepository.CountAsync(filter);
            var list = await bgRepository.GetListAsync(filter, sort: BirthdayGiftRepositoty.Sort.Descending(e => e.ID).Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<BirthdayGiftCoupon>>(count, list);
        }


        #endregion

        #region 增加分组操作
        //增加分组，insert
        public static async Task InsertGroup(CouponGroup model)
        {
            model.CreateTime = DateTime.Now;
            await groupRepository.InsertAsync(model);
        }
        //更新 分组 信息
        public static async Task UpdateGroup(CouponGroup model)
        {
            model.UpdateTime = DateTime.Now;
            await groupRepository.FindOneAndUpdateAsync(e => e.ID == model.ID, model);
        }

        //分组ID 获取券分组信息
        public static async Task<CouponGroup> GetBirthdayGiftCouponGroupById(long mallId, long cGroupID)
        {
            return await groupRepository.GetAsync(e => e.ID == cGroupID && e.MallID == mallId && !e.IsDel);
        }

        //卡级ID 获取分组中券信息
        public static async Task<CouponGroup> GetBirthdayGiftCouponByCardID(long mallId, long ruleID, long couponChannel, long cardID)
        {
            return await groupRepository.GetAsync(e => e.CardID == cardID && e.MallID == mallId && e.CouponChannel == couponChannel && e.CouponInfoList.Any(f => f.CouponRulesID == ruleID) && !e.IsDel);
        }

        //券投放表 ID ，获取分组信息
        public static async Task<List<CouponGroup>> GetBirthdayGiftGroupByCID(long mallId, long ruleID, long couponChannel)
        {
            return await groupRepository.GetListAsync(e => e.MallID == mallId && e.CouponChannel == couponChannel && e.CouponInfoList.Any(f => f.CouponRulesID == ruleID) && !e.IsDel);
        }

        //根据 渠道ID 卡级ID 获取分组信息
        public static async Task<CouponGroup> GetGroupListByCardID(long mallId, long couponChannel, long cardID)
        {
            return await groupRepository.GetAsync(e => e.CardID == cardID && e.MallID == mallId && e.CouponChannel == couponChannel && !e.IsDel);
        }

        //券分组信息
        public static async Task<Tuple<long, List<CouponGroup>>> GetBirthdayGiftCouponGroupList(long mallId, long? couponChannel, long? cardID, int pageIndex = 0, int pageSize = 10)
        {
            var filter = BirthdayGiftGroupRepositoty.Filter.Where(e => e.MallID == mallId && !e.IsDel);

            if (couponChannel.HasValue)
            {
                filter = BirthdayGiftGroupRepositoty.Filter.And(filter, BirthdayGiftGroupRepositoty.Filter.Where(e => e.CouponChannel == couponChannel));
            }
            if (cardID.HasValue)
            {
                filter = BirthdayGiftGroupRepositoty.Filter.And(filter, BirthdayGiftGroupRepositoty.Filter.Where(e => e.CardID == cardID));
            }
            if (pageIndex == 0)
            {
                var allList = await groupRepository.GetListAsync(filter, sort: BirthdayGiftGroupRepositoty.Sort.Descending(e => e.ID).Descending(e => e.UpdateTime));
                return new Tuple<long, List<CouponGroup>>(0, allList);
            }
            var count = await groupRepository.CountAsync(filter);
            var list = await groupRepository.GetListAsync(filter, sort: BirthdayGiftGroupRepositoty.Sort.Descending(e => e.ID).Descending(e => e.UpdateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<CouponGroup>>(count, list);
        }




        #endregion

        #region 券领取记录

        public static async Task<Tuple<long, List<ReceiveCouponRecord>>> GetReceiveCouponRecordList(long mallId, long? uid, long? groupID, long? CouponChannel, DateTime? receiveTimeStart, DateTime? receiveTimeEnd, int pageIndex = 0, int pageSize = 10)
        {
            var filter = BirthdayGiftRecordRepositoty.Filter.Where(e => e.MallID == mallId);
            if (uid.HasValue)
            {
                filter = BirthdayGiftRecordRepositoty.Filter.And(filter, BirthdayGiftRecordRepositoty.Filter.Where(e => e.UID == uid.Value));
            }
            if (groupID.HasValue)
            {
                filter = BirthdayGiftRecordRepositoty.Filter.And(filter, BirthdayGiftRecordRepositoty.Filter.Where(e => e.CouponGroupID == groupID.Value));
            }
            if (CouponChannel.HasValue)
            {
                filter = BirthdayGiftRecordRepositoty.Filter.And(filter, BirthdayGiftRecordRepositoty.Filter.Where(e => e.CouponChannel == CouponChannel.Value));
            }
            if (receiveTimeStart.HasValue)
            {
                filter = BirthdayGiftRecordRepositoty.Filter.And(filter, BirthdayGiftRecordRepositoty.Filter.Gt(x => x.CreateTime, receiveTimeStart.Value));
            }
            if (receiveTimeEnd.HasValue)
            {
                filter = BirthdayGiftRecordRepositoty.Filter.And(filter, BirthdayGiftRecordRepositoty.Filter.Lte(x => x.CreateTime, receiveTimeEnd.Value));
            }

            if (pageIndex == 0)
            {
                var allList = await recordRepository.GetListAsync(filter, sort: BirthdayGiftRecordRepositoty.Sort.Descending(e => e.ID).Descending(e => e.CreateTime));
                return new Tuple<long, List<ReceiveCouponRecord>>(0, allList);
            }
            var count = await recordRepository.CountAsync(filter);
            var list = await recordRepository.GetListAsync(filter, sort: BirthdayGiftRecordRepositoty.Sort.Descending(e => e.ID).Descending(e => e.CreateTime), limit: pageSize, skip: (pageIndex - 1) * pageSize);
            return new Tuple<long, List<ReceiveCouponRecord>>(count, list);
        }


        #endregion 

    }
}
