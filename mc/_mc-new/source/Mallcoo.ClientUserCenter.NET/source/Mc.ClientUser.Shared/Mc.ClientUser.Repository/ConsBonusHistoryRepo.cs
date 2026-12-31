using Mc.ClientUser.BaseRepository.Mongo;
using Mc.ClientUser.Entity;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.Repository
{
    public class ConsBonusHistoryRepo : BaseRepository.Mongo.ClientUserConsumeBaseRepository_Mongo<ConsBonusHistory, long>
    {
        /// <summary>
        /// 消费积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<List<ConsBonusHistory>> GetList(int consBonusOrigin, long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus=null, DateTime? createStartTime = null, DateTime? createEndTime = null,Mc.ClientUser.Enum.DataStatus? dataStatus=null, int? cardtypeid=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, consBonusOrigin: consBonusOrigin, payType: payType,bonusVerifyStatus:bonusVerifyStatus,createStartTime:createStartTime,createEndTime:createEndTime, dataStatus: dataStatus, cardtypeid: cardtypeid);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        /// <summary>
        /// 消费积分历史列表（pager）
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallId"></param>
        /// <param name="bonusStartTime"></param>
        /// <param name="bonusEndTime"></param>
        /// <param name="status"></param>
        /// <param name="key"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<Tuple<List<ConsBonusHistory>, long>> GetTupleList(int consBonusOrigin, long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null,double? amountStart=null,double? amountEnd=null, int? cardtypeid=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilter(mallId, startTime, endTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, consBonusOrigin: consBonusOrigin, payType: payType,bonusVerifyStatus:bonusVerifyStatus,createStartTime:createStartTime,createEndTime:createEndTime, dataStatus: dataStatus,amountStart:amountStart,amountEnd:amountEnd, cardtypeid: cardtypeid);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            long count = await CountAsync(filter);

            return new Tuple<List<ConsBonusHistory>, long>(list, count);
        }
        /// <summary>
        /// 获取历史Count
        /// </summary>
        /// <param name="count"></param>
        /// <param name="mallID"></param>
        /// <param name="shopID"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public async Task<long> GetCount(int consBonusOrigin = -1, long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string refID = "", string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus=null,DateTime ? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null,double? amountStart=null,double? amountEnd=null, int? cardtypeid=null)
        {
            var filter = GetFilter(mallId: mallId, startTime: startTime, endTime: endTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, consBonusOrigin: consBonusOrigin, payType: payType,bonusVerifyStatus:bonusVerifyStatus, createStartTime: createStartTime, createEndTime: createEndTime,dataStatus:dataStatus,amountStart:amountStart,amountEnd:amountEnd,cardtypeid:cardtypeid);
            long count = await CountAsync(filter);
            return count;
        }

        public async Task<List<ConsBonusHistory>> GetListExport(long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus=null, DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null, int? cardtypeid=null, int pageSize = 10, long? id = null)
        {
            FilterDefinition<ConsBonusHistory> filter;
            if (id.HasValue)
            {
                filter = GetFilter(mallId, startTime, endTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType,bonusVerifyStatus:bonusVerifyStatus, createStartTime: createStartTime, createEndTime: createEndTime,dataStatus:dataStatus,cardtypeid:cardtypeid, id: id.Value);
            }
            else
            {
                filter = GetFilter(mallId, startTime, endTime, mobile: mobile, cardNo: cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType,bonusVerifyStatus:bonusVerifyStatus, createStartTime: createStartTime, createEndTime: createEndTime,dataStatus:dataStatus,cardtypeid:cardtypeid);
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }
        public FilterDefinition<ConsBonusHistory> GetFilter(long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null,DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null,double? amountStart=null,double? amountEnd=null, int? cardtypeid=null, long? id = null, int consBonusOrigin = -1)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            if (mallId.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId.Value));
            }

            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                //var endtime = endTime.Value.AddDays(1).AddSeconds(-1);
                var endtime = endTime.Value;
                filterList.Add(Filter.Lte(x => x.TradeTime, endtime));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (!string.IsNullOrEmpty(cardNo))
            {
                filterList.Add(Filter.Eq(x => x.CardNo, cardNo));
            }

            if (consBonusOrigin > 0)
            {
                filterList.Add(Filter.Eq(x => x.ConsBonusOrigin, (Mc.ClientUser.Enum.ConsBonusOrigin)consBonusOrigin));
            }

            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }

            if (!string.IsNullOrEmpty(shopName))
            {
                shopName.Replace("+", "\\+");
                filterList.Add(Filter.Where(x => x.ShopName.ToLower().Contains(shopName.ToLower())));
            }

            if (payType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PayType, payType.Value));
            }

            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                var endtime = createEndTime.Value; //createEndTime.Value.AddDays(1).AddSeconds(-1);
                filterList.Add(Filter.Lte(x => x.CreateTime, endtime));
            }
            if (bonusVerifyStatus.HasValue)
            {
                //filterList.Add(Filter.Eq(x => x.BonusVerifyStatus, bonusVerifyStatus.Value));
                if (bonusVerifyStatus.Value == Enum.BonusVerifyStatus.Normal)
                {
                    filterList.Add(Filter.Where(x => x.AuditStatus == null || x.AuditStatus == Enum.BonusVerifyStatus.Normal));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.AuditStatus, bonusVerifyStatus.Value));
                }
            }
            if (dataStatus.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.DataStatus, dataStatus.Value));
                filterList.Add(Filter.Where(x => x.AuditStatus == null || x.AuditStatus == Enum.BonusVerifyStatus.Normal || x.AuditStatus == Enum.BonusVerifyStatus.Verified));
            }

            if (amountStart.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.Amount, amountStart.Value));
            }
            if (amountEnd.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.Amount, amountEnd.Value));
            }

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            if (cardtypeid.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.CardTypeID, cardtypeid.Value));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ConsBonusHistory>> GetListrExcel(int consBonusOrigin, int pageIndex = 1, int pageSize = 10000, long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null,Mc.ClientUser.Enum.DataStatus? dataStatus=null,double? amountStart=null,double? amountEnd=null)
        {
            var filter = GetFilter(mallId, startTime, endTime, mobile, cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType,bonusVerifyStatus:bonusVerifyStatus, createStartTime: createStartTime, createEndTime: createEndTime, consBonusOrigin: consBonusOrigin,dataStatus:dataStatus);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize, (pageIndex - 1) * pageSize);
            return list;

        }

        public async Task<List<ConsBonusHistory>> GetListrExcel(int consBonusOrigin, int pageSize = 10000, long? mallId = null, DateTime? startTime = null, DateTime? endTime = null, string mobile = "", string cardNo = "", string tradeSerialNo = "", string shopName = "", Enum.PayType? payType = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null, DateTime? createStartTime = null, DateTime? createEndTime = null, Mc.ClientUser.Enum.DataStatus? dataStatus = null,double?amountStart=null,double?amountEnd=null, long? id = null, int? cardtypeid = null)
        {
            var filter = GetFilter(mallId, startTime, endTime, mobile, cardNo, tradeSerialNo: tradeSerialNo, shopName: shopName, payType: payType,bonusVerifyStatus:bonusVerifyStatus, createStartTime: createStartTime, createEndTime: createEndTime, consBonusOrigin: consBonusOrigin,dataStatus:dataStatus,amountStart:amountStart,amountEnd:amountEnd, cardtypeid: cardtypeid, id: id);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;

        }

        public async Task<long> GetCountByMallId(long mallId, long? shopID, string tradeSerialNo = "", long userID = 0, double? amount = null, DateTime? tradeTime = null)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            filterList.Add(Filter.Eq(x => x.MallID, mallId));
            if (shopID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            if (!string.IsNullOrWhiteSpace(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }
            if (userID != 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID));
            }
            if (amount.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Amount, amount.Value));
            }
            if (tradeTime.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.TradeTime, tradeTime.Value));
            }
            var filter = Filter.And(filterList);

            return await CountAsync(filter);
        }

        public async Task<List<ConsBonusHistory>> GetListByRefreshData(int pageSize = 10, long? id = null)
        {
            FilterDefinition<ConsBonusHistory> filter;
            if (id.HasValue)
            {
                filter = GetFilterByRefreshData(id: id.Value);
            }
            else
            {
                filter = GetFilterByRefreshData();
            }

            var list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }

        public FilterDefinition<ConsBonusHistory> GetFilterByRefreshData(long? id = null)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();

            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }
            filterList.Add(Filter.Gte(x => x.CreateTime, Convert.ToDateTime("2017-6-1 00:00:00")));
            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<long> GetCountByRefreshData()
        {
            var filter = GetFilterByRefreshData();
            long count = await CountAsync(filter);
            return count;
        }

        public async Task<List<ConsBonusHistory>> GetListWeb(long mallId = 0, long shopId = 0, long userId = 0, DateTime? startTime = null, DateTime? endTime = null, string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, Enum.ConsBonusOrigin? consBonusOrigin = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null,Enum.PayType? payType=null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterWeb(mallId, shopId, userId, startTime, endTime, tradeSerialNo, createStartTime, createEndTime, consBonusOrigin, bonusVerifyStatus,payType);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.TradeTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public async Task<long> GetCountWeb(long mallId = 0, long shopId = 0, long userId = 0, DateTime? startTime = null, DateTime? endTime = null, string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, Enum.ConsBonusOrigin? consBonusOrigin = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null, Enum.PayType? payType = null, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterWeb(mallId, shopId, userId, startTime, endTime, tradeSerialNo, createStartTime, createEndTime, consBonusOrigin, bonusVerifyStatus,payType);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<ConsBonusHistory> GetFilterWeb(long mallId = 0, long shopId = 0, long userId = 0, DateTime? startTime = null, DateTime? endTime = null, string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, Enum.ConsBonusOrigin? consBonusOrigin = null, Enum.BonusVerifyStatus? bonusVerifyStatus = null, Enum.PayType? payType = null)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            if (mallId > 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId));
            }
            if (shopId > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopId));
            }
            if (userId > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userId));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.TradeTime, endTime.Value));
            }
            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }
            if (consBonusOrigin.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ConsBonusOrigin, consBonusOrigin.Value));
            }
            if (payType.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.PayType, payType.Value));
            }
            if (bonusVerifyStatus.HasValue)
            {
                //filterList.Add(Filter.Eq(x => x.BonusVerifyStatus, bonusVerifyStatus.Value));
                if (bonusVerifyStatus.Value == Enum.BonusVerifyStatus.Normal)
                {
                    filterList.Add(Filter.Where(x => x.AuditStatus == null || x.AuditStatus == Enum.BonusVerifyStatus.Normal));
                }
                else
                {
                    filterList.Add(Filter.Eq(x => x.AuditStatus, bonusVerifyStatus.Value));
                }
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ConsBonusHistory>> GetListWebForOpen(long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, Enum.ConsBonusOrigin? consBonusOrigin = null, List<Enum.BonusVerifyStatus?> bonusVerifyStatusList = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterWebForOpen(mallId, shopId, userId, mobile, startTime, endTime, tradeSerialNo, createStartTime, createEndTime, consBonusOrigin, bonusVerifyStatusList,id);
            var list =  await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            return list;
        }

        public async Task<long> GetCountWebForOpen(long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, Enum.ConsBonusOrigin? consBonusOrigin = null, List<Enum.BonusVerifyStatus?> bonusVerifyStatusList = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterWebForOpen(mallId, shopId, userId, mobile, startTime, endTime, tradeSerialNo, createStartTime, createEndTime, consBonusOrigin, bonusVerifyStatusList,id);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<ConsBonusHistory> GetFilterWebForOpen(long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, Enum.ConsBonusOrigin? consBonusOrigin = null, List<Enum.BonusVerifyStatus?> bonusVerifyStatusList = null, long? id = null)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            if (mallId > 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId));
            }
            if (shopId > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopId));
            }
            if (userId > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userId));
            }
            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.TradeTime, endTime.Value));
            }
            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }
            if (consBonusOrigin.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.ConsBonusOrigin, consBonusOrigin.Value));
            }
            if (bonusVerifyStatusList!=null && bonusVerifyStatusList.Count>0)
            {
                if (bonusVerifyStatusList.Contains(Enum.BonusVerifyStatus.Normal))
                {
                    filterList.Add(Filter.Where(x => x.AuditStatus == null || bonusVerifyStatusList.Contains(x.AuditStatus)));
                }
                else
                {
                    filterList.Add(Filter.Where(x => bonusVerifyStatusList.Contains(x.AuditStatus)));
                }
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            filterList.Add(Filter.Ne(x => x.DataStatus, Enum.DataStatus.Invalid));//过滤掉标记为作废状态的数据

            var filter = Filter.And(filterList);
            return filter;
        }


        public async Task<List<ConsBonusHistory>> GetListInterface(List<long> idList, long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, string deviceId = "", string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterInterface(idList, mallId, shopId, userId, mobile, startTime, endTime, deviceId, tradeSerialNo, createStartTime, createEndTime, id);
            List<ConsBonusHistory> list = new List<ConsBonusHistory>();
            /// pageSize等于0时获取全部
            if ((idList != null && idList.Count > 0) || pageSize == 0)
            {
                list = await GetListAsync(filter, null, Sort.Descending(x => x.ID));
            }
            else
            {
                list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);
            }

            return list;
        }

        public async Task<long> GetCountInterface(List<long> idList, long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, string deviceId = "", string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null)
        {
            var filter = GetFilterInterface(idList, mallId, shopId, userId, mobile, startTime, endTime, deviceId, tradeSerialNo, createStartTime, createEndTime, id);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<ConsBonusHistory> GetFilterInterface(List<long> idList, long mallId = 0, long shopId = 0, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, string deviceId = "", string tradeSerialNo = "", DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            if (idList != null && idList.Count > 0)
            {
                filterList.Add(Filter.Where(x => idList.Contains(x.ID)));
            }
            else
            {
                if (mallId > 0)
                {
                    filterList.Add(Filter.Eq(x => x.MallID, mallId));
                }
                if (shopId > 0)
                {
                    filterList.Add(Filter.Eq(x => x.ShopID, shopId));
                }
                if (userId > 0)
                {
                    filterList.Add(Filter.Eq(x => x.UserID, userId));
                }

                if (!string.IsNullOrEmpty(mobile))
                {
                    filterList.Add(Filter.Eq(x => x.Mobile, mobile));
                }
                if (startTime.HasValue)
                {
                    filterList.Add(Filter.Gte(x => x.TradeTime, startTime.Value));
                }
                if (endTime.HasValue)
                {
                    filterList.Add(Filter.Lte(x => x.TradeTime, endTime.Value));
                }
                if (createStartTime.HasValue)
                {
                    filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
                }
                if (createEndTime.HasValue)
                {
                    filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
                }
                if (!string.IsNullOrEmpty(deviceId))
                {
                    filterList.Add(Filter.Eq(x => x.DeviceID, deviceId));
                }
                if (!string.IsNullOrEmpty(tradeSerialNo))
                {
                    filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
                }
                if (id.HasValue)
                {
                    filterList.Add(Filter.Lt(x => x.ID, id.Value));
                }
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ConsBonusHistory>> GetListInterfaceV2(List<long> mallIdlist, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null, int pageSize = 10)
        {
            var filter = GetFilterInterfaceV2(mallIdlist, userId, mobile, startTime, endTime, createStartTime, createEndTime, id);
            List<ConsBonusHistory> list = new List<ConsBonusHistory>();

            list = await GetListAsync(filter, null, Sort.Descending(x => x.ID), pageSize);


            return list;
        }

        public async Task<long> GetCountInterfaceV2(List<long> mallIdlist, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null)
        {
            var filter = GetFilterInterfaceV2(mallIdlist, userId, mobile, startTime, endTime, createStartTime, createEndTime, id);
            long count = await CountAsync(filter);
            return count;
        }

        public FilterDefinition<ConsBonusHistory> GetFilterInterfaceV2(List<long> mallIdlist, long userId = 0, string mobile = "", DateTime? startTime = null, DateTime? endTime = null, DateTime? createStartTime = null, DateTime? createEndTime = null, long? id = null)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();

            if (mallIdlist != null && mallIdlist.Count > 0)
            {
                filterList.Add(Filter.In(x => x.MallID, mallIdlist));
            }
            if (userId > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userId));
            }

            if (!string.IsNullOrEmpty(mobile))
            {
                filterList.Add(Filter.Eq(x => x.Mobile, mobile));
            }
            if (startTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.TradeTime, startTime.Value));
            }
            if (endTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.TradeTime, endTime.Value));
            }
            if (createStartTime.HasValue)
            {
                filterList.Add(Filter.Gte(x => x.CreateTime, createStartTime.Value));
            }
            if (createEndTime.HasValue)
            {
                filterList.Add(Filter.Lte(x => x.CreateTime, createEndTime.Value));
            }
            if (id.HasValue)
            {
                filterList.Add(Filter.Lt(x => x.ID, id.Value));
            }

            //不等于作废状态(过滤作废状态数据)
            filterList.Add(Filter.Ne(x => x.DataStatus, Enum.DataStatus.Invalid));

            var filter = Filter.And(filterList);
            return filter;
        }

        public async Task<List<ConsBonusHistory>> GetListWeb(long mallId = 0, long shopId = 0, long userId = 0, int pageIndex = 1, int pageSize = 10)
        {
            var filter = GetFilterWeb(mallId, shopId, userId);
            var list = await GetListAsync(filter, null, Sort.Descending(x => x.TradeTime), pageSize, (pageIndex - 1) * pageSize);
            return list;
        }

        public FilterDefinition<ConsBonusHistory> GetFilterWeb(long mallId = 0, long shopId = 0, long userId = 0)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            if (mallId > 0)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallId));
            }
            if (shopId > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopId));
            }
            if (userId > 0)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userId));
            }

            var filter = Filter.And(filterList);
            return filter;
        }

        /// <summary>
        /// 查询消费积分数据-强弱参数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopCode"></param>
        /// <param name="tradeNo"></param>
        /// <param name="amount"></param>
        /// <param name="tradeTime"></param>
        /// <param name="deviceID"></param>
        /// <param name="tradeSerialNo"></param>
        /// <param name="appChannelID"></param>
        /// <param name="consBonusOrigin"></param>
        /// <param name="isEqConsBonusOrigin">消费来源条件是否等于(true:等于，false:不等于)</param>
        /// <param name="isTradeTimeTwoMinutesAround">消费时间是否前后两分钟查询(true:前后两分钟范围查询，false:等于查询)</param>
        /// <returns></returns>
        public async Task<ConsBonusHistory> GetConsBonusToInterface(long? mallID = null, long? userID = null, long? shopID = null, string shopCode = "", string tradeNo = "", double? amount = null, DateTime? tradeTime = null, string deviceID = "", string tradeSerialNo = "")
        {
            var filter = GetConsBonusFilterToInterface(mallID, userID, shopID, shopCode, tradeNo, amount, tradeTime, deviceID, tradeSerialNo);

            return await GetAsync(filter);
        }

        /// <summary>
        /// 查询消费积分数据条件-强弱参数
        /// </summary>
        /// <param name="mallID"></param>
        /// <param name="userID"></param>
        /// <param name="shopID"></param>
        /// <param name="shopCode"></param>
        /// <param name="tradeNo"></param>
        /// <param name="amount"></param>
        /// <param name="tradeTime"></param>
        /// <param name="deviceID"></param>
        /// <param name="tradeSerialNo"></param>
        /// <returns></returns>
        private FilterDefinition<ConsBonusHistory> GetConsBonusFilterToInterface(long? mallID, long? userID, long? shopID, string shopCode, string tradeNo, double? amount, DateTime? tradeTime, string deviceID, string tradeSerialNo)
        {
            List<FilterDefinition<ConsBonusHistory>> filterList = new List<FilterDefinition<ConsBonusHistory>>();
            if (mallID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.MallID, mallID.Value));
            }
            if (userID.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.UserID, userID.Value));
            }
            if (shopID.HasValue && shopID.Value > 0)
            {
                filterList.Add(Filter.Eq(x => x.ShopID, shopID.Value));
            }
            else if (!string.IsNullOrEmpty(shopCode))
            {
                filterList.Add(Filter.Eq(x => x.ShopCode, shopCode));
            }
            if (!string.IsNullOrEmpty(tradeNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeNo, tradeNo));
            }
            if (amount.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.Amount, amount.Value));
            }
            if (tradeTime.HasValue)
            {
                filterList.Add(Filter.Eq(x => x.TradeTime, tradeTime.Value));

            }
            if (!string.IsNullOrEmpty(deviceID))
            {
                filterList.Add(Filter.Eq(x => x.DeviceID, deviceID));
            }
            if (!string.IsNullOrEmpty(tradeSerialNo))
            {
                filterList.Add(Filter.Eq(x => x.TradeSerialNo, tradeSerialNo));
            }

            //积分审核状态为正常积分
            filterList.Add(Filter.Where(x => x.AuditStatus == null || x.AuditStatus == Enum.BonusVerifyStatus.Normal || x.AuditStatus == Enum.BonusVerifyStatus.Verified));
            filterList.Add(Filter.Ne(x => x.DataStatus, Enum.DataStatus.Invalid));
            var filter = Filter.And(filterList);

            return filter;
        }
    }
}
