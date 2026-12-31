using Mc.Custom.Entity.Coupons;
using Mc.Custom.Entity.Import;
using Mc.Custom.Enum.Coupon;
using Mc.Custom.MP.Repository;
using Mc.Custom.MP.Repository.HXDCoupon;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Business
{
    public static class CouponBusiness
    {
        private static XYTGHGiftCouponSettingRepository xytghGiftCouponSettingRepository = MongoDB.Repository.RepositoryContainer.Resolve<XYTGHGiftCouponSettingRepository>();
        private static XYTGHGiftCouponAuditSettingRepository xytghGiftCouponAuditSettingRepository = MongoDB.Repository.RepositoryContainer.Resolve<XYTGHGiftCouponAuditSettingRepository>();
        private static XYTGHGiftCouponRecordRepository xytghGiftCouponRecordRepository = MongoDB.Repository.RepositoryContainer.Resolve<XYTGHGiftCouponRecordRepository>();

        private static HXDCouponRuleRepository hxdCouponRuleRepository = MongoDB.Repository.RepositoryContainer.Resolve<HXDCouponRuleRepository>();

        private static HXDCouponVerificationRepository hxdCouponVerificationRepository = MongoDB.Repository.RepositoryContainer.Resolve<HXDCouponVerificationRepository>();

        //三亚国际免税城 现金券领取活动
        private static CustomCouponRecordRepository cashCouponRecordRepository = MongoDB.Repository.RepositoryContainer.Resolve<CustomCouponRecordRepository>();

        //三亚国旅消费返券活动后台配置
        private static HXDCouponRebateRepository hxdCouponRebateRepository = MongoDB.Repository.RepositoryContainer.Resolve<HXDCouponRebateRepository>();


        private static CouponNotifyTaskRepository<ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest> couponSendNotifyTaskRepository => MongoDB.Repository.RepositoryContainer.Resolve<CouponNotifyTaskRepository<ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest>>();

        public static async Task GetBonusGiftCoupons(long mallid)
        {

        }

        #region 兴业太古汇
        public static async Task<bool> XYTGHGiftCouponSettingExist(long id, long mallId, string cardVoucherRuleNo, DateTime startTime, DateTime endTime, bool isDel = false)
        {
            if (id == 0)
            {
                return await xytghGiftCouponSettingRepository.ExistsAsync(o => o.MallID == mallId && o.CardVoucherRuleNo == cardVoucherRuleNo && o.IsDel == isDel && ((o.StartTime >= startTime && o.StartTime <= endTime) || (o.EndTime >= startTime && o.EndTime <= endTime)));
            }
            else
            {
                return await xytghGiftCouponSettingRepository.ExistsAsync(o => o.ID != id && o.MallID == mallId && o.CardVoucherRuleNo == cardVoucherRuleNo && o.IsDel == isDel && ((o.StartTime >= startTime && o.StartTime <= endTime) || (o.EndTime >= startTime && o.EndTime <= endTime)));
            }
        }
        public static async Task<List<XYTGHGiftCouponSetting>> GetXYTGHGiftCouponSettingList(long mallId, string activityId = null)
        {
            if (string.IsNullOrEmpty(activityId))
            {
                return await xytghGiftCouponSettingRepository.GetListAsync(o => o.MallID == mallId);
            }
            return await xytghGiftCouponSettingRepository.GetListAsync(o => o.MallID == mallId && o.ActivityID == activityId);
        }
        public static async Task<Tuple<long, List<XYTGHGiftCouponSetting>>> GetXYTGHGiftCouponSettingList(long mallId, string cardVoucherRuleID, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            return await xytghGiftCouponSettingRepository.GetListAsync(mallId, cardVoucherRuleID, couponName, activityId, activityName, giftId, giftName, startStartTime, endStartTime, startEndTime, endEndTime, pageIndex, pageSize);
        }

        public static async Task<Tuple<long, List<XYTGHGiftCouponSetting>>> GetXYTGHGiftCouponSettingListGroupByActivity(long mallId, string cardVoucherRuleID, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 10)
        {
            var result = await xytghGiftCouponSettingRepository.GetListGroupByActivityAsync(mallId, cardVoucherRuleID, couponName, activityId, activityName, giftId, giftName, startStartTime, endStartTime, startEndTime, endEndTime, pageIndex, pageSize);

            return result;
        }

        public static async Task<XYTGHGiftCouponSetting> GetXYTGHGiftCouponSetting(long mallId, long id, bool isDel = false)
        {
            return await xytghGiftCouponSettingRepository.GetAsync(o => o.MallID == mallId && o.ID == id && o.IsDel == isDel);
        }

        public static async Task<List<XYTGHGiftCouponSetting>> GetXYTGHGiftCouponSettingList(long mallId, string activityId, DateTime startTime, DateTime endTime, bool isDel = false)
        {
            return await xytghGiftCouponSettingRepository.GetListAsync(o => o.MallID == mallId && o.ActivityID == activityId && o.StartTime == startTime && o.EndTime == endTime && o.IsDel == isDel);
        }

        public static async Task<XYTGHGiftCouponSetting> GetXYTGHGiftCouponSettingByCouponRecord(long mallId, XYTGHGiftCouponRecord record)
        {
            return await xytghGiftCouponSettingRepository.GetAsync(o => o.MallID == mallId && o.CardVoucherRuleID == record.CardVoucherRuleID && o.StartTime <= record.SendTime && o.EndTime >= record.SendTime);
        }

        public static async Task<List<XYTGHGiftCouponSetting>> GetXYTGHGiftCouponSettingsByCardVoucherRuleIds(long mallId, IEnumerable<long> cardVoucherIds)
        {
            return await xytghGiftCouponSettingRepository.GetListAsync(o => o.MallID == mallId && cardVoucherIds.Contains(o.CardVoucherRuleID));
        }

        public static async Task<List<XYTGHGiftCouponSetting>> GetListBySameActivityAsync(long mallId, XYTGHGiftCouponSetting entity)
        {
            return await xytghGiftCouponSettingRepository.GetListBySameActivityAsync(mallId, entity);
        }

        public static async Task SaveXYTGHGiftCouponSetting(XYTGHGiftCouponSetting entity)
        {
            var log = new Entity.XYTGH.XYTGHMPCouponSettingLog()
            {
                MallID = entity.MallID,
                ItemName = $"活动：{entity.ActivityID},{entity.ActivityName};券：{entity.CardVoucherRuleNo},{entity.CouponName};礼品：{entity.GiftID},{entity.GiftName};",
                Page = "券关联关系设置",
                Operator = entity.Updator,
                OperatorID = entity.UpdatorID,
                Action = entity.ID == 0 ? "新增" : "修改",
            };
            if (entity.IsDel)
            {
                log.Action = "删除";
            }
            await xytghGiftCouponSettingRepository.SaveOne(entity);
            log.ItemID = entity.ID;
            log.Time = entity.UpdateTime.Value;
            //记录日志
            await XYTGHMPCouponSettingLogBusiness.Insert(log);
        }

        public static async Task SaveXYTGHGiftCouponSettingList(List<XYTGHGiftCouponSetting> entitys)
        {
            foreach (var item in entitys)
            {
                await SaveXYTGHGiftCouponSetting(item);
            }
        }

        public static async Task SaveXYTGHGiftCouponRecord(XYTGHGiftCouponRecord entity)
        {
            await xytghGiftCouponRecordRepository.SaveOne(entity);
        }

        public static async Task RemoveXYTGHGiftCouponRecord(long mallId, long id)
        {
            await xytghGiftCouponRecordRepository.DeleteOneAsync(o => o.MallID == mallId && o.ID == id);
        }

        public static async Task SaveXYTGHGiftCouponAuditSetting(XYTGHGiftCouponAuditSetting entity)
        {
            await xytghGiftCouponAuditSettingRepository.SaveOne(entity);
        }

        public static async Task DeleteXYTGHGiftCouponAuditSetting(XYTGHGiftCouponAuditSetting entity)
        {
            await xytghGiftCouponAuditSettingRepository.DeleteOne(entity);
        }

        public static async Task<List<XYTGHGiftCouponRecord>> GetXYTGHGiftCouponRecordList(long mallId)
        {
            return await xytghGiftCouponRecordRepository.GetListAsync(o => o.MallID == mallId);
        }
        public static async Task<List<XYTGHGiftCouponRecord>> GetXYTGHGiftCouponRecordList(long mallId, IEnumerable<long> settingIds)
        {
            return await xytghGiftCouponRecordRepository.GetListAsync(mallId, settingIds);
        }
        public static async Task<List<XYTGHGiftCouponRecord>> GetXYTGHGiftCouponRecordList(long mallId, IEnumerable<long> cardVoucherRuleIds = null, IEnumerable<string> cardVoucherRuleNos = null, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, int pageIndex = 1, int pageSize = 0)
        {
            return (await xytghGiftCouponRecordRepository.GetListAsync(mallId, cardVoucherRuleIds, cardVoucherRuleNos, startStartTime, endStartTime, startEndTime, endEndTime, pageIndex, pageSize)).Item2;
        }
        public static async Task<Tuple<long, List<XYTGHGiftCouponRecord>>> GetXYTGHGiftCouponRecordList(long mallId, string cardVoucherRuleNo, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startStartTime = null, DateTime? endStartTime = null, DateTime? startEndTime = null, DateTime? endEndTime = null, string TraceID = "", DateTime? startSendTime = null, DateTime? endSendTime = null, bool? hasSetting = null, int pageIndex = 1, int pageSize = 10)
        {
            return await xytghGiftCouponRecordRepository.GetListAsync(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startStartTime, endStartTime, startEndTime, endEndTime, TraceID, startSendTime, endSendTime, hasSetting, pageIndex, pageSize);
        }
        public static async Task<List<XYTGHGiftCouponRecord>> GetXYTGHGiftCouponRecordListHasSettingAsync(long mallId, DateTime startSendTime, DateTime endSendTime)
        {
            return await xytghGiftCouponRecordRepository.GetListHasSettingAsync(mallId, startSendTime, endSendTime);
        }
        public static async Task<XYTGHGiftCouponRecord> GetXYTGHGiftCouponRecord(long mallId, long id)
        {
            return await xytghGiftCouponRecordRepository.GetAsync(o => o.MallID == mallId && o.ID == id);
        }

        public static async Task<List<XYTGHGiftCouponAuditSetting>> GetXYTGHGiftCouponAuditSettingList(long mallId, IEnumerable<long> ids)
        {
            return await xytghGiftCouponAuditSettingRepository.GetListAsync(mallId, ids);
        }

        public static async Task<List<XYTGHGiftCouponAuditSetting>> GetXYTGHGiftCouponAuditSettingList(long mallId, long couponSettingId)
        {
            var setting = await xytghGiftCouponSettingRepository.GetAsync(o => o.MallID == mallId && o.IsDel == false && o.ID == couponSettingId);
            if (setting == null)
            {
                return null;
            }

            var settings = await xytghGiftCouponSettingRepository.GetListAsync(o => o.MallID == mallId && o.IsDel == false && o.ActivityID == setting.ActivityID && o.StartTime == setting.StartTime & o.EndTime == setting.EndTime);

            var settingIds = settings.Select(o => o.ID);

            List<XYTGHGiftCouponAuditSetting> result = await xytghGiftCouponAuditSettingRepository.GetListAsync(mallId, settingIds);

            if (result == null || result.Count == 0)
            {
                result = new List<XYTGHGiftCouponAuditSetting>();
                var settingList = await xytghGiftCouponSettingRepository.GetListAsync(o => o.MallID == mallId && o.ActivityID == setting.ActivityID && o.StartTime == setting.StartTime && o.EndTime == setting.EndTime);
                foreach (var item in settingList)
                {
                    result.Add(new XYTGHGiftCouponAuditSetting()
                    {
                        XYTGHGiftCouponSettingID = item.ID,
                        MallID = item.MallID,
                        ActivityID = item.ActivityID,
                        ActivityName = item.ActivityName,
                        GiftID = item.GiftID,
                        GiftName = item.GiftName,
                        StartTime = item.StartTime,
                        EndTime = item.EndTime,
                        CouponName = item.CouponName,
                        CardVoucherRuleID = item.CardVoucherRuleID,
                        CardVoucherRuleNo = item.CardVoucherRuleNo,
                        IsDel = item.IsDel,
                    });
                }
            }
            return result;
        }
        public static async Task<Tuple<long, List<XYTGHGiftCouponAuditSetting>>> GetXYTGHGiftCouponAuditSettingList(long mallId, string cardVoucherRuleNo, string couponName, string activityId, string activityName, string giftId, string giftName, DateTime? startTime = null, DateTime? endTime = null, int pageIndex = 1, int pageSize = 10)
        {
            return await xytghGiftCouponAuditSettingRepository.GetListAsync(mallId, cardVoucherRuleNo, couponName, activityId, activityName, giftId, giftName, startTime, endTime, pageIndex, pageSize);
        }

        #endregion

        #region 河心岛 券规则
        public static async Task<Tuple<List<HXDCouponRule>, long>> GetHXDCouponRuleList(long mallID, HXCCouponRuleType ruleType, string shopName, HXCCouponRuleStatus? ruleStatus, int pageSize = 10, int pageIndex = 1, HXCCouponType couponType = HXCCouponType.Vouchers)
        {
            return await hxdCouponRuleRepository.GetRuleList(mallID, ruleType, shopName, ruleStatus, pageSize, pageIndex, couponType);
        }

        /// <summary>
        /// 根据ID获取券规则配置
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<HXDCouponRule> GetHXDRuleByID(long id)
        {
            return await hxdCouponRuleRepository.GetRuleByID(id);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task HXDUpdateCouponRule(HXDCouponRule model)
        {
            await hxdCouponRuleRepository.UpdateCouponRule(model);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task HXDInsertCouponRule(HXDCouponRule model)
        {
            await hxdCouponRuleRepository.InsertRule(model);
        }

        public static async Task HXDDeleteRule(long ruleID, HXDCouponRule model)
        {
            await hxdCouponRuleRepository.DeleteRule(ruleID, model);
        }

        #region 河心岛 券核销记录

        /// <summary>
        /// 根据ID获取券核销明细
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public static async Task<HXDCouponRecord> GetHXDCouponRecordByID(long id)
        {
            return await hxdCouponVerificationRepository.GetVerificationRecordByID(id);
        }

        /// <summary>
        /// 更新核销记录
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task HXDUpdateCouponRecord(HXDCouponRecord model)
        {
            await hxdCouponVerificationRepository.UpdateCouponRecord(model);
        }


        public static async Task<Tuple<List<HXDCouponRecord>, long>> GetHXDCouponVerificationList(long mallID, HXCCouponRuleType ruleType, string mobile, string tradeSerialNo, int pageSize = 10, int pageIndex = 1, HXCCouponType couponType = HXCCouponType.Vouchers)
        {
            return await hxdCouponVerificationRepository.GetVerificationRecordList(mallID, ruleType, mobile, tradeSerialNo, pageSize, pageIndex, couponType, false);
        }
        //河心岛 券 撤销核销记录
        public static async Task<Tuple<List<HXDCouponRecord>, long>> GetHXDCouponRefundList(long mallID, HXCCouponRuleType ruleType, string mobile, string tradeSerialNo, int pageSize = 10, int pageIndex = 1, HXCCouponType couponType = HXCCouponType.Vouchers)
        {
            return await hxdCouponVerificationRepository.GetVerificationRecordList(mallID, ruleType, mobile, tradeSerialNo, pageSize, pageIndex, couponType, true);
        }



        #endregion


        #endregion

        #region 消息订阅队列暂存
        public static async Task SaveMQCouponSendMultipleNotify(IEnumerable<ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest> entitys)
        {
            //存储到数据库
            await couponSendNotifyTaskRepository.SaveNewTaskList(entitys.Select(o => new CouponNotifyTask<ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest>() { MallID = o.Data.MallID, MallType = o.MallType, NotifyType = 1, TraceID = o.Data.TraceID, UID = o.Data.UserID, NotifyData = o }));
        }
        public static async Task<IEnumerable<KeyValuePair<long, ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest>>> GetMQCouponSendMultipleNotify(int num)
        {
            var list = await couponSendNotifyTaskRepository.GetTaskListAsync(num);
            if (list == null)
            {
                return null;
            }
            return list.Select(o => new KeyValuePair<long, ClientApp.Service.ContractModel.Coupons.MQCouponSendNotifyRequest>(o.ID, o.NotifyData));
        }
        public static async Task RemoveMQCouponSendMultipleNotify(IEnumerable<long> ids)
        {
            await couponSendNotifyTaskRepository.RemoveTaskList(ids);
        }
        #endregion

        #region 旅悦荟 现金券领取日志
        public static async Task<Tuple<List<CustomCouponRecord>, long>> GetCashCouponRecordList(long mallID, string mobile, long? userID, int pageSize = 10, int pageIndex = 1)
        {
            return await cashCouponRecordRepository.GetCashCouponRecordList(mallID, mobile, userID, pageSize, pageIndex);
        }

        #endregion


        #region 旅悦荟 消费返券活动定制后台
        public static async Task<Tuple<List<HXDCouponRebate>, long>> GetCouponRebateList(long mallID, string name, long? aID, int pageSize = 10, int pageIndex = 1)
        {
            return await hxdCouponRebateRepository.GetCouponRebateList(mallID, name, aID, pageSize, pageIndex);
        }
        public static async Task<HXDCouponRebate> GetCouponRebateByID(long aID)
        {
            return await hxdCouponRebateRepository.GetCouponRebateByID(aID);
        }
        public static async Task<bool> IsHasOnlineActivity(long mallID, long? id)
        {
            var filter = HXDCouponRebateRepository.Filter.Where(e => e.MallID == mallID && e.Status == HXDCouponRebateStatus.OnLine);
            if (id.HasValue && id.Value > 0)
            {
                filter = HXDCouponRebateRepository.Filter.And(filter, HXDCouponRebateRepository.Filter.Where(e => e.ID != id));
            }
            return await hxdCouponRebateRepository.ExistsAsync(filter);
        }

        /// <summary>
        /// 更新信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task UpdateCouponRebate(HXDCouponRebate model)
        {
            await hxdCouponRebateRepository.UpdateCouponRebateAsync(model.ID, model);
        }

        /// <summary>
        /// 插入信息
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public static async Task InsertCouponRebate(HXDCouponRebate model)
        {
            await hxdCouponRebateRepository.InsertCouponRebate(model);
        }
        public static async Task<bool> UpdateCouponRebateOffline(long mallid, long id)
        {
            var filter = HXDCouponRebateRepository.Filter.Where(e => e.MallID == mallid && e.ID != id);
            var updator = Builders<HXDCouponRebate>.Update.Set(e => e.Status, HXDCouponRebateStatus.offLine);
            return await hxdCouponRebateRepository.UpdateManyAsync(filter, update: updator) != null;
        }

        #endregion



    }
}
